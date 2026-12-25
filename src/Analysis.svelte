<script>
  import { invoke } from '@tauri-apps/api/core'
  import { methods, groups, format } from './methods.js'
  import { Calculator } from '@lucide/svelte'
  let {tab, profiles, selected, population, minimum, mutations, report=$bindable()} = $props()
  let method = $state(groups[tab][0])
  let roles = $derived(methods[method][1])
  let ids = $state([])
  let lr = $state(false)
  let result = $state(null)
  let error = $state('')
  let busy = $state(false)
  let inputs = $derived(ids.map(id=>profiles.find(p=>p.id===id)))
  let isLR = $derived(lr || methods[method][2])
  function reset() {
    ids = [selected,...profiles.map(p=>p.id).filter(id=>id!==selected)].slice(0,roles.length)
    while(ids.length<roles.length) ids.push('')
    lr = false
  }
  reset()
  $effect(()=>{
    const key = JSON.stringify([inputs, method, population, minimum, mutations, isLR])
    if (key) { result=null; report=null; error='' }
  })
  async function calculate() {
    busy=true
    error=''
    try {
      result=await invoke('calculate',{profiles:inputs,pop:population,method,lr:isLR,minimum,maxMutations:mutations ?? 2})
      report=[
        [methods[method][0],...inputs.map(p=>p.name)],
        ['Локус',...roles,'Частоты','Прямая гипотеза','Обратная гипотеза','LR'],
        ...result.rows.map(r=>[r.marker,...r.genotypes,r.frequencies.join(' / '),r.direct,r.reverse,r.direct/r.reverse]),
        ['Итого',...roles.map(()=>''),'',result.direct,result.reverse,result.lr]
      ]
    } catch (e) {error=String(e)}
    finally {busy=false}
  }
</script>
<div class="calculation">
  <label>Метод<select bind:value={method} onchange={reset}>{#each groups[tab] as id}<option value={id}>{methods[id][0]}</option>{/each}</select></label>
  <label>Расчёт<select bind:value={lr} disabled={methods[method][2]}>
    {#if !methods[method][2]}<option value={false}>Вероятность случайного совпадения</option>{/if}
    <option value={true}>Отношение правдоподобия (LR)</option></select></label>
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
  </div>
  {#if result.skipped.length}<p>Пропущены: {result.skipped.join(', ')}</p>{/if}
  <div class="scroll"><table>
    <thead><tr><th>Локус</th>{#each roles as role}<th>{role}</th>{/each}<th>Частоты</th><th>Прямая</th>{#if isLR}<th>Обратная</th><th>LR</th>{/if}</tr></thead>
    <tbody>{#each result.rows as row}
      <tr><th>{row.marker}{row.mutation?' *':''}</th>{#each row.genotypes as g}<td>{g}</td>{/each}<td>{row.frequencies.join(' · ')}</td>
        <td>{format(row.direct)}</td>{#if isLR}<td>{format(row.reverse)}</td><td>{format(row.direct/row.reverse)}</td>{/if}
      </tr>
    {/each}</tbody>
  </table></div>
{/if}
