<script>
  import { X } from '@lucide/svelte'
  import { selectProfiles } from './imports.js'
  import ProfileImport from './ProfileImport.svelte'
  let {profile, pop, expert, oncancel, onapply} = $props()
  import { untrack } from 'svelte'
  let name = $state(untrack(()=>profile.name))
  let kind = $state(untrack(()=>profile.kind))
  let items = $state([])
  let error = $state('')
  let busy = $state(false)
  function initialFields() {
    const fields = pop.loci.map(m=>({marker:m.name, value:'', run:'', panel:''}))
    for (const locus of profile.loci) {
      const key = locus.name.toLowerCase()
      const marker = pop.loci.find(m=>m.name.toLowerCase()===key || m.aliases.some(a=>a.toLowerCase()===key))
      const field = fields.find(f=>f.marker === marker?.name && !f.value)
      const value = {value:locus.alleles.join(' '), run:locus.run, panel:locus.panel}
      if (field) Object.assign(field, value)
      else fields.push({marker:locus.name, ...value})
    }
    return fields
  }
  let fields = $state(untrack(initialFields))
  let filled = $derived(fields.filter(f=>f.value.trim()).length)
  function currentLoci() {
    return fields.filter(f=>f.value.trim()).map(f=>({
      name:f.marker, run:f.run, panel:f.panel,
      alleles:[...new Set(f.value.trim().split(/[\s,;]+/))]
    }))
  }
  async function load() {
    error = ''
    busy = true
    try { items = await selectProfiles() }
    catch (e) { error = String(e) }
    finally { busy = false }
  }
  function addLoci(loci) {
    for (const locus of loci) {
      const field = fields.find(f=>f.marker.toLowerCase()===locus.name.toLowerCase())
      const value = {value:locus.alleles.join(' '), run:locus.run, panel:locus.panel}
      if (field) Object.assign(field, value)
      else fields.push({marker:locus.name, ...value})
    }
    items = []
  }
  function apply() {
    onapply({...profile, kind, name:name.trim(), loci:currentLoci()})
  }
</script>
<div class="overlay">
  <div class="dialog editor" inert={items.length>0} role="dialog" aria-modal="true" aria-label="Редактор профиля">
    <h2>{profile.name?'Изменить профиль':'Новый профиль'}<button class="icon" onclick={oncancel} aria-label="Закрыть"><X size={18}/></button></h2>
    <label>Название <input bind:value={name} placeholder="Название профиля"/></label>
    {#if expert}<label>Тип <select bind:value={kind}><option value={1}>Экспертный</option><option value={2}>Контрольный</option><option value={3}>Профиль</option></select></label>{/if}
    {#if error}<div class="error">{error}</div>{/if}
    <div class="scroll">
      <table><thead><tr><th>Локус</th><th>Аллели через пробел</th><th>Частоты</th></tr></thead>
      <tbody>{#each fields as field}
        {@const marker=pop.loci.find(m=>m.name===field.marker)}
        <tr title={[field.panel,field.run].filter(Boolean).join(' · ')}><th>{field.marker}</th><td><input aria-label={field.marker} bind:value={field.value}/></td>
          <td>{#if field.value.trim()}{field.value.trim().split(/[\s,;]+/).map(a=>marker?.alleles[a]?.value ?? '?').join(' · ')}{/if}</td></tr>
      {/each}</tbody></table>
    </div>
    <div class="actions"><span>Локусов: {filled}</span><div class="fill"></div>
      <button disabled={busy} onclick={load}>Добавить из файлов</button>
      <button onclick={oncancel}>Отмена</button><button class="primary" disabled={!name.trim() || !filled} onclick={apply}>Сохранить</button>
    </div>
  </div>
</div>
{#if items.length}
  <ProfileImport {items} {pop} current={currentLoci()} onselect={addLoci} oncancel={()=>items=[]}/>
{/if}
