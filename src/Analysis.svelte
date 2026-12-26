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
    if (key) { result=null; report=null; error='' }
  })
  async function calculate() {
    busy=true
    error=''
    try {
      const request = {profiles:inputs,pop:population,method,lr:isLR,minimum,maxMutations:mutations ?? 2}
      const calculated = await invoke('calculate',request)
      if (request.method !== method || request.pop !== population || request.lr !== isLR ||
          request.minimum !== minimum || request.maxMutations !== (mutations ?? 2) ||
          request.profiles !== inputs) return
      result = calculated
      const headings = isLR ? ['Прямая гипотеза','Обратная гипотеза','LR'] : ['P','1 / P']
      const values = row => (isLR ? [row.direct,row.reverse,row.direct/row.reverse] : [row.direct,1/row.direct]).map(format)
      report=[
        [methods[method][0],...inputs.map(p=>p.name)],
        ['Локус',...roles,'Частоты',...headings],
        ...result.rows.map(r=>[r.marker,...r.genotypes,r.frequencies.join(' / '),...values(r)]),
        ['Итого',...roles.map(()=>''),'',...values(result)]
      ]
      if (probability) report.push(['Вероятность, %',100/(1+result.direct)])
      if (result.skipped.length) report.push(['Пропущенные локусы',result.skipped.join(', ')])
      if (result.rows.some(r=>r.mutation)) report.push(['Отмеченные локусы', result.rows.filter(r=>r.mutation).map(r=>r.marker).join(', ')])
      if (result.unknown.length) report.push(['Неизвестные аллели',result.unknown.join(', ')])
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
  <button class="primary" onclick={calculate} disabled={busy || inputs.some(p=>!p)}><Calculator size={17}/>Рассчитать</button>
</div>
{#if error}<div class="error">{error}</div>{/if}
{#if result}
  <div class="subbar">
    <strong>{result.rows.length} локусов</strong>
    <span>Прямая: {format(result.direct)}</span>
    {#if isLR}<span>Обратная: {format(result.reverse)}</span><strong>LR = {format(result.lr)}</strong>
    {:else}<strong>1 / P = {format(1/result.direct)}</strong>{/if}
    {#if probability}<strong>PP = {(100/(1+result.direct)).toFixed(6)} %</strong>{/if}
  </div>
  {#if result.skipped.length}<p>Пропущены: {result.skipped.join(', ')}</p>{/if}
  {#if result.unknown.length}<p>Аллели вне справочника: {result.unknown.join(', ')}. При отсутствии частоты используется значение 1, как в Lite.GL.</p>{/if}
  <div class="scroll"><table>
    <thead><tr><th>Локус</th>{#each roles as role}<th>{role}</th>{/each}<th>Частоты</th><th>Прямая</th>{#if isLR}<th>Обратная</th><th>LR</th>{/if}</tr></thead>
    <tbody>{#each result.rows as row}
      <tr><th>{row.marker}{row.mutation?' *':''}</th>{#each row.genotypes as g}<td>{g}</td>{/each}<td>{row.frequencies.join(' · ')}</td>
        <td>{format(row.direct)}</td>{#if isLR}<td>{format(row.reverse)}</td><td>{format(row.direct/row.reverse)}</td>{/if}
      </tr>
    {/each}</tbody>
  </table></div>
{/if}
