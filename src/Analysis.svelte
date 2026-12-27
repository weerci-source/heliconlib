<script>
  import { invoke } from '@tauri-apps/api/core'
  import { methods, groups, format } from './methods.js'
  import { Calculator } from '@lucide/svelte'
  let {tab, profiles, selected, population, minimum, mutations, report=$bindable()} = $props()
  let method = $state('')
  let roles = $derived(methods[method][1])
  let ids = $state([])
  let lr = $state(false)
  let probability = $state(false)
  let hasProbability = $derived(['CA','CAA','Direct'].includes(method))
  let result = $state(null)
  let pending = $state.raw(null)
  let error = $state('')
  let busy = $state(false)
  let inputs = $derived(ids.map(id=>profiles.find(p=>p.id===id)))
  let isLR = $derived(methods[method][2] ?? lr)
  function reset() {
    ids = roles.map((_,i)=>i===0 ? selected : '')
    lr = methods[method][2] ?? false
    probability = false
  }
  function initialize() {
    method = groups[tab][0]
    reset()
  }
  initialize()
  $effect(()=>{
    const key = JSON.stringify([inputs, method, population, minimum, mutations, isLR, probability])
    if (key) { result=null; pending=null; report=null; error='' }
  })
  function showResult(calculated) {
    result = calculated
    const headings = isLR ? ['Прямая гипотеза','Обратная гипотеза','LR'] : ['P','1 / P']
    const values = row => (isLR ? [row.direct,row.reverse,row.direct/row.reverse] : [row.direct,1/row.direct]).map(format)
    report=[
      [methods[method][0],...inputs.map(p=>p.name)],
      ['Локус',...roles,'Частоты',...headings],
      ...result.rows.map(r=>[r.marker,...r.genotypes,frequencies(r),...values(r)]),
      ['Итого',...roles.map(()=>''),'',...values(result)]
    ]
    if (probability) report.push(['Вероятность, %',100/(1+result.direct)])
    if (result.skipped.length) report.push(['Пропущенные локусы',result.skipped.join(', ')])
    if (result.excluded.length) report.push(['Исключены по выбору пользователя',result.excluded.join(', ')])
    if (result.rows.some(r=>r.mutation)) report.push(['Отмеченные локусы', result.rows.filter(r=>r.mutation).map(r=>r.marker).join(', ')])
    if (result.unknown.length) report.push(['Неизвестные аллели',result.unknown.join(', ')])
  }
  function frequencies(row) {
    const values = row.frequencies.join(' · ')
    return row.mutation_rate === null ? values : values + ' · μ = ' + row.mutation_rate
  }
  function review(dialog) {
    dialog.showModal()
    return {destroy:()=>dialog.close()}
  }
  async function calculate(excludeMutations=false) {
    pending=null
    result=null
    report=null
    busy=true
    error=''
    try {
      const request = {profiles:inputs,pop:population,method,lr:isLR,minimum,maxMutations:mutations ?? 2,excludeMutations}
      const calculated = await invoke('calculate',request)
      if (request.method !== method || request.pop !== population || request.lr !== isLR ||
          request.minimum !== minimum || request.maxMutations !== (mutations ?? 2) ||
          request.profiles !== inputs) return
      if (calculated.rows.some(row=>row.mutation)) pending=calculated
      else showResult(calculated)
    } catch (e) {error=String(e)}
    finally {busy=false}
  }
</script>
<div class="calculation">
  <label>Метод<select bind:value={method} onchange={reset}>{#each groups[tab] as id}<option value={id}>{methods[id][0]}</option>{/each}</select></label>
  <label>Расчёт<select bind:value={lr} onchange={()=>probability=false} disabled={methods[method][2] !== undefined}>
    {#if !methods[method][2]}<option value={false}>Вероятность случайного совпадения</option>{/if}
    {#if methods[method][2] !== false}<option value={true}>Отношение правдоподобия (LR)</option>{/if}</select></label>
  {#if hasProbability && !isLR}
    <label><input type="checkbox" bind:checked={probability}/>Вероятность в процентах (PP)</label>
  {/if}
  {#each roles as role,i}
    <label>{role}<select bind:value={ids[i]}><option value="">Выберите профиль</option>
      {#each profiles as p}<option value={p.id} disabled={ids.includes(p.id) && ids[i]!==p.id}>{p.name}</option>{/each}
    </select></label>
  {/each}
  <button class="primary" onclick={()=>calculate()} disabled={busy || inputs.some(p=>!p)}><Calculator size={17}/>Рассчитать</button>
</div>
{#if error}<div class="error">{error}</div>{/if}
{#if pending}
  <dialog class="dialog" use:review aria-labelledby="review-title" oncancel={()=>pending=null}>
    <h2 id="review-title">Несовпадения аллелей</h2>
    <div class="scroll"><table>
      <thead><tr><th>Локус</th>{#each roles as role}<th>{role}</th>{/each}<th>В расчёте</th></tr></thead>
      <tbody>
        {#each pending.rows.filter(row=>row.mutation) as row}
          <tr><th>{row.marker}</th>{#each row.genotypes as g}<td>{g}</td>{/each}
            <td>{row.mutation_rate === null ? 'По методу' : 'Мутация μ = ' + row.mutation_rate}</td>
          </tr>
        {/each}
      </tbody>
    </table></div>
    <div class="actions">
      <button onclick={()=>pending=null}>Отмена</button>
      <button disabled={pending.rows.every(row=>row.mutation)} onclick={()=>calculate(true)}>Исключить локусы</button>
      <button class="primary" onclick={()=>{showResult(pending); pending=null}}>Учесть в расчёте</button>
    </div>
  </dialog>
{/if}
{#if result}
  <div class="subbar">
    <strong>{result.rows.length} локусов</strong>
    <span>Прямая: {format(result.direct)}</span>
    {#if isLR}<span>Обратная: {format(result.reverse)}</span><strong>LR = {format(result.lr)}</strong>
    {:else}<strong>1 / P = {format(1/result.direct)}</strong>{/if}
    {#if probability}<strong>PP = {(100/(1+result.direct)).toFixed(6)} %</strong>{/if}
  </div>
  {#if result.skipped.length}<p>Пропущены: {result.skipped.join(', ')}</p>{/if}
  {#if result.excluded.length}<p>Исключены из расчёта: {result.excluded.join(', ')}</p>{/if}
  {#if result.unknown.length}<p>Аллели вне справочника: {result.unknown.join(', ')}. При отсутствии частоты используется значение 1, как в Lite.GL.</p>{/if}
  <div class="scroll"><table>
    <thead><tr><th>Локус</th>{#each roles as role}<th>{role}</th>{/each}<th>Частоты</th><th>Прямая</th>{#if isLR}<th>Обратная</th><th>LR</th>{/if}</tr></thead>
    <tbody>{#each result.rows as row}
      <tr><th>{row.marker}{row.mutation?' *':''}</th>{#each row.genotypes as g}<td>{g}</td>{/each}<td>{frequencies(row)}</td>
        <td>{format(row.direct)}</td>{#if isLR}<td>{format(row.reverse)}</td><td>{format(row.direct/row.reverse)}</td>{/if}
      </tr>
    {/each}</tbody>
  </table></div>
{/if}
