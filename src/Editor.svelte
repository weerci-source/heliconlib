<script>
  import { X } from '@lucide/svelte'
  let {profile, pop, expert, oncancel, onapply} = $props()
  import { untrack } from 'svelte'
  let name = $state(untrack(()=>profile.name))
  let kind = $state(untrack(()=>profile.kind))
  let fields = $state(untrack(()=>[...new Set([...pop.loci.map(m=>m.name),...profile.loci.map(l=>l.name)])].map(marker=>{
    const original = profile.loci.find(l=>l.name.toLowerCase()===marker.toLowerCase())
    return {marker, value:original?.alleles.join(' ') || '', run:original?.run || '', panel:original?.panel || ''}
  })))
  let filled = $derived(fields.filter(f=>f.value.trim()).length)
  function apply() {
    const loci=fields.filter(f=>f.value.trim()).map(f=>({
      name:f.marker, run:f.run, panel:f.panel,
      alleles:[...new Set(f.value.trim().split(/[\s,;]+/))]
    }))
    onapply({...profile, kind, name:name.trim(), loci})
  }
</script>
<div class="overlay">
  <div class="dialog editor" role="dialog" aria-modal="true" aria-label="Редактор профиля">
    <h2>{profile.name?'Изменить профиль':'Новый профиль'}<button class="icon" onclick={oncancel} aria-label="Закрыть"><X size={18}/></button></h2>
    <label>Название <input bind:value={name} placeholder="Название профиля"/></label>
    {#if expert}<label>Тип <select bind:value={kind}><option value={1}>Экспертный</option><option value={2}>Контрольный</option></select></label>{/if}
    <div class="scroll">
      <table><thead><tr><th>Локус</th><th>Аллели через пробел</th><th>Частоты</th></tr></thead>
      <tbody>{#each fields as field}
        {@const marker=pop.loci.find(m=>m.name===field.marker)}
        <tr><th>{field.marker}</th><td><input aria-label={field.marker} bind:value={field.value}/></td>
          <td>{#if field.value.trim()}{field.value.trim().split(/[\s,;]+/).map(a=>marker?.alleles[a]?.value ?? '?').join(' · ')}{/if}</td></tr>
      {/each}</tbody></table>
    </div>
    <div class="actions"><span>Локусов: {filled}</span><div class="fill"></div>
      <button onclick={oncancel}>Отмена</button><button class="primary" disabled={!name.trim() || !filled} onclick={apply}>Сохранить</button>
    </div>
  </div>
</div>
