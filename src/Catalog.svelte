<script>
  import {invoke} from '@tauri-apps/api/core'
  import {open, save, confirm} from '@tauri-apps/plugin-dialog'
  import {readTextFile, writeTextFile} from '@tauri-apps/plugin-fs'
  import {Plus, Pencil, ArrowUp, ArrowDown, Trash2} from '@lucide/svelte'

  let {catalog=$bindable(), population=$bindable(), safe} = $props()
  let pop = $derived(catalog.find(p=>p.id===population))
  let query = $state('')
  let draft = $state(null)
  let index = $state(-1)
  let alleles = $state([])
  let aliases = $state('')
  let editingName = $state(false)
  let name = $state('')
  let error = $state('')
  const filters = [{name:'Популяция Lite.GL', extensions:['ppl']}]

  async function commit(list, id=population) {
    await invoke('save_catalog',{populations:list})
    catalog = list
    population = id
    draft = null
    editingName = false
  }
  async function changeLoci(loci) {
    const next = loci.map((marker,i)=>({...marker,order:i+1}))
    await commit(catalog.map(p=>p.id===population?{...p,loci:next}:p))
  }
  function edit(marker) {
    index = marker ? pop.loci.indexOf(marker) : -1
    draft = marker ? $state.snapshot(marker) : {
      name:'',id:Math.max(0,...pop.loci.map(m=>m.id))+1,enabled:true,minimum:0.0003,mutation:0.001,aliases:[],alleles:{},order:0
    }
    aliases = draft.aliases.join(', ')
    alleles = Object.entries(draft.alleles).map(([name,f])=>({name,...f}))
    error = ''
  }
  async function apply() {
    try {
      const entries = alleles.map(a=>[a.name.trim(),{value:a.value,id:a.id}])
      if (new Set(entries.map(([n])=>n)).size!==entries.length) throw 'Аллели повторяются'
      const marker = {...draft,name:draft.name.trim(),aliases:aliases.split(',').map(a=>a.trim()).filter(Boolean),alleles:Object.fromEntries(entries)}
      const loci = [...pop.loci]
      if (index===-1) loci.push(marker)
      else loci[index]=marker
      await changeLoci(loci)
    } catch (e) { error=String(e) }
  }
  async function move(marker,delta) {
    const i=pop.loci.indexOf(marker)
    const loci=[...pop.loci]
    loci.splice(i,1)
    loci.splice(i+delta,0,marker)
    await changeLoci(loci)
  }
  async function remove(marker) {
    if (await confirm('Удалить локус «'+marker.name+'» из популяции?',{title:'Lite.GL'}))
      await changeLoci(pop.loci.filter(m=>m!==marker))
  }
  async function addPopulation(data) {
    const id=Math.max(...catalog.map(p=>p.id))+1
    await commit([...catalog,{...data,id}],id)
  }
  async function importPop() {
    const path=await open({filters})
    if (path) await addPopulation(await invoke('read_population',{text:await readTextFile(path)}))
  }
  async function exportPop() {
    const path=await save({defaultPath:pop.name,filters})
    if (path) await writeTextFile(path,await invoke('write_population',{pop}))
  }
  async function deletePopulation() {
    if (!await confirm('Удалить популяцию «'+pop.name+'»?',{title:'Lite.GL'})) return
    const list=catalog.filter(p=>p.id!==population)
    await commit(list,list[0].id)
  }
</script>

<div class="subbar">
  <strong>Популяция {pop.name}</strong>
  <button onclick={()=>{name='';editingName=true}}>Копировать</button>
  <button onclick={()=>{name=pop.name;editingName=true}}>Переименовать</button>
  <button disabled={catalog.length===1} onclick={()=>safe(deletePopulation)}>Удалить</button>
  <button onclick={()=>safe(importPop)}>Импорт .ppl</button>
  <button onclick={()=>safe(exportPop)}>Экспорт .ppl</button>
</div>
{#if editingName}
  <div class="subbar"><input bind:value={name} placeholder="Название популяции"/>
    <button disabled={!name.trim()} onclick={()=>safe(()=>addPopulation({...pop,name:name.trim()}))}>Создать копию</button>
    <button disabled={!name.trim()} onclick={()=>safe(()=>commit(catalog.map(p=>p===pop?{...p,name:name.trim()}:p)))}>Переименовать</button>
    <button onclick={()=>editingName=false}>Отмена</button>
  </div>
{/if}
<div class="subbar">
  <button onclick={()=>edit(null)}><Plus size={16}/>Локус</button>
  <div class="fill"></div><input placeholder="Поиск локуса" bind:value={query}/>
</div>
<div class="scroll"><table>
  <thead><tr><th>Локус</th><th>Расчёт</th><th>Мин. частота</th><th>Мутация</th><th>Аллели и частоты</th><th>Действия</th></tr></thead>
  <tbody>{#each pop.loci.filter(m=>[m.name,...m.aliases].some(n=>n.toLowerCase().includes(query.toLowerCase()))) as m}
    <tr><th><button onclick={()=>edit(m)}>{m.name}</button></th><td>{m.enabled?'Да':'Нет'}</td><td>{m.minimum}</td><td>{m.mutation}</td>
      <td class="frequencies">{#each Object.entries(m.alleles) as [a,f]}<span><b>{a}</b> {f.value}</span>{/each}</td>
      <td><button class="icon" title="Изменить" onclick={()=>edit(m)}><Pencil size={16}/></button>
        <button class="icon" title="Вверх" disabled={m===pop.loci[0]} onclick={()=>safe(()=>move(m,-1))}><ArrowUp size={16}/></button>
        <button class="icon" title="Вниз" disabled={m===pop.loci.at(-1)} onclick={()=>safe(()=>move(m,1))}><ArrowDown size={16}/></button>
        <button class="icon" title="Удалить" disabled={pop.loci.length===1} onclick={()=>safe(()=>remove(m))}><Trash2 size={16}/></button>
      </td>
    </tr>
  {/each}</tbody>
</table></div>
{#if draft}
  <div class="overlay"><div class="dialog editor" role="dialog" aria-modal="true">
    <h2>Локус</h2>
    <label>Название <input bind:value={draft.name}/></label>
    <label>Синонимы <input placeholder="Через запятую" bind:value={aliases}/></label>
    <div class="actions">
      <label><input type="checkbox" bind:checked={draft.enabled}/>Расчёт</label>
      <label>Мин. частота <input type="number" min="0" max="1" step="any" bind:value={draft.minimum}/></label>
      <label>Мутация <input type="number" min="0" max="1" step="any" bind:value={draft.mutation}/></label>
    </div>
    <div class="scroll"><table><thead><tr><th>Аллель</th><th>Частота</th><th></th></tr></thead>
      <tbody>{#each alleles as allele,i}
        <tr><td><input aria-label="Аллель" bind:value={allele.name}/></td>
          <td><input aria-label="Частота" type="number" min="0" max="1" step="any" bind:value={allele.value}/></td>
          <td><button class="icon" title="Удалить аллель" onclick={()=>alleles.splice(i,1)}><Trash2 size={16}/></button></td></tr>
      {/each}</tbody></table>
    </div>
    {#if error}<div class="error">{error}</div>{/if}
    <div class="actions">
      <button onclick={()=>alleles.push({name:'',value:0,id:Math.max(0,...alleles.map(a=>a.id))+1})}><Plus size={16}/>Аллель</button>
      <div class="fill"></div><button onclick={()=>draft=null}>Отмена</button><button class="primary" onclick={apply}>Сохранить</button>
    </div>
  </div></div>
{/if}
