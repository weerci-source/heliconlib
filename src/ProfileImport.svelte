<script>
  import { invoke } from '@tauri-apps/api/core'
  import { untrack } from 'svelte'

  let { items, current, pop, onselect, oncancel } = $props()
  let selected = $state(untrack(()=>current ? [] : items.map(item=>item.profile.id)))
  let preview = $state(null)
  let busy = $state(false)
  let error = $state('')
  let selectedLoci = $derived(preview?.filter(row=>!row.existing && row.choice).map(row=>row.choice) ?? [])

  function describe(locus) {
    return [locus.alleles.join(', '), locus.panel, locus.run].filter(Boolean).join(' · ')
  }

  async function next() {
    busy = true
    error = ''
    try {
      if (preview) {
        await onselect(selectedLoci)
        return
      }
      const sources = items.filter(item=>selected.includes(item.profile.id)).map(item=>item.profile)
      if (!current) {
        await onselect(sources)
        return
      }
      const rows = await invoke('preview_loci', {pop:pop.id, current, sources})
      preview = rows.map(row=>({
        ...row,
        choice: row.choices.length === 1 && !row.existing ? row.choices[0] : null
      }))
    } catch (e) {
      error = String(e)
    } finally {
      busy = false
    }
  }
</script>

<div class="overlay">
  <div class="dialog import-dialog" role="dialog" aria-modal="true" aria-labelledby="import-title">
    {#if preview}
      <h2 id="import-title">Дополнить профиль</h2>
      <p>Заполненные локусы сохранятся. Для разных генотипов выберите один вариант или пропустите локус.</p>
      <div class="scroll">
        <table>
          <thead><tr><th>Локус</th><th>В профиле</th><th>Из файлов</th></tr></thead>
          <tbody>
            {#each preview as row}
              <tr>
                <th>{row.name}</th>
                <td>{row.existing?.alleles.join(', ') ?? '—'}</td>
                <td>
                  {#if row.existing}
                    {#each row.choices as locus}
                      <div>{describe(locus)}</div>
                    {/each}
                  {:else}
                    <select aria-label={row.name} bind:value={row.choice}>
                      <option value={null}>Пропустить</option>
                      {#each row.choices as locus}
                        <option value={locus}>{describe(locus)}</option>
                      {/each}
                    </select>
                  {/if}
                </td>
              </tr>
            {/each}
          </tbody>
        </table>
      </div>
    {:else}
      <h2 id="import-title">Выберите профили</h2>
      <div class="actions">
        <button disabled={busy} onclick={()=>selected=items.map(item=>item.profile.id)}>Все</button>
        <button disabled={busy} onclick={()=>selected=[]}>Снять выбор</button>
        <button disabled={busy} onclick={()=>selected=items.filter(item=>!selected.includes(item.profile.id)).map(item=>item.profile.id)}>Инвертировать</button>
      </div>
      <div class="scroll">
        {#each items as {file, profile}}
          <label class="selection">
            <input type="checkbox" disabled={busy} value={profile.id} bind:group={selected}/>
            <span>{profile.name}<small>{file}</small></span>
            <div class="fill"></div>
            {profile.loci.length}
          </label>
        {/each}
      </div>
    {/if}
    {#if error}<div class="error">{error}</div>{/if}
    <div class="actions">
      <button disabled={busy} onclick={oncancel}>Отмена</button>
      {#if preview}
        <button disabled={busy} onclick={()=>{preview=null;error=''}}>Назад</button>
        <button class="primary" disabled={busy || !selectedLoci.length} onclick={next}>Добавить локусы ({selectedLoci.length})</button>
      {:else}
        <button class="primary" disabled={busy || !selected.length} onclick={next}>{current?'Проверить':'Импортировать'} ({selected.length})</button>
      {/if}
    </div>
  </div>
</div>
