<script>
  import { onMount } from 'svelte'
  import { invoke } from '@tauri-apps/api/core'
  import { open } from '@tauri-apps/plugin-dialog'
  import { readFile } from '@tauri-apps/plugin-fs'

  let custom = $state(false)
  let busy = $state(false)
  let error = $state('')

  onMount(async () => {
    try {
      custom = await invoke('has_word_template')
    } catch (e) {
      error = String(e)
    }
  })

  async function change(reset) {
    busy = true
    error = ''
    try {
      let template = null
      if (!reset) {
        const path = await open({filters:[{name:'Документ Word', extensions:['docx']}]})
        if (!path) return
        const bytes = await readFile(path)
        if (bytes.length > 10 * 1024 * 1024) throw 'Размер шаблона Word превышает 10 МБ'
        template = Array.from(bytes)
      }
      await invoke('set_word_template', {template})
      custom = !reset
    } catch (e) {
      error = String(e)
    } finally {
      busy = false
    }
  }
</script>

<h3>Шаблон Word · {custom ? 'Пользовательский' : 'Стандартный'}</h3>
<p>В документе DOCX впишите <code>{'{{TABLE}}'}</code> отдельным абзацем на месте таблицы.</p>
<div class="actions">
  <button disabled={busy} onclick={()=>change(false)}>Выбрать DOCX</button>
  {#if custom}
    <button disabled={busy} onclick={()=>change(true)}>Вернуть стандартный</button>
  {/if}
</div>
{#if error}<div class="error">{error}</div>{/if}
