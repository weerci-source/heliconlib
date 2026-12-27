<script>
  import { invoke } from '@tauri-apps/api/core'
  import { open, save, confirm } from '@tauri-apps/plugin-dialog'
  import { readFile, readTextFile, writeTextFile } from '@tauri-apps/plugin-fs'
  import { onMount } from 'svelte'

  let { settings, onrestore, onimport } = $props()
  let access = $state(null)
  let role = $state('admin')
  let password = $state('')
  let confirmation = $state('')
  let busy = $state(false)
  let message = $state('')
  let error = $state('')
  let canManage = $derived(access && (!access.configured || access.role==='admin'))
  let filters = [{name:'Резервная копия Lite.GL',extensions:['lgbak']}]

  async function refresh() {
    access = await invoke('access_status')
  }
  onMount(()=>{
    refresh().catch(e=>error=String(e))
    const timer=setInterval(()=>refresh().catch(e=>error=String(e)),10000)
    return ()=>clearInterval(timer)
  })
  async function run(task) {
    if (busy) return
    busy = true
    error = ''
    message = ''
    try {
      await task()
      await refresh()
    } catch (e) { error=String(e) }
    finally { busy=false }
  }
  async function credentials() {
    if (canManage && password!==confirmation) throw 'Пароли не совпадают'
    await invoke(canManage?'set_password':'login',{role,password})
    password=''
    confirmation=''
    message = 'Права доступа обновлены'
  }
  async function backup() {
    const path = await save({defaultPath:'LiteGL-'+new Date().toISOString().slice(0,10),filters})
    if (!path) return
    const text=await invoke('make_backup',{settings})
    await writeTextFile(path,text)
    message='Копия сохранена'
  }
  async function restore() {
    const path=await open({filters})
    if (!path) return
    const text=await readTextFile(path)
    const [profiles,populations]=await invoke('check_backup',{text})
    if (!await confirm('Заменить текущие профили, популяции и настройки данными из копии?\nПрофилей: '+profiles+'\nПопуляций: '+populations,{kind:'warning',title:'Восстановление базы'})) return
    const restored=await invoke('restore_backup',{text})
    await onrestore(restored)
    message='База восстановлена'
  }
  async function importLegacy() {
    const path = await open({filters:[
      {name:'База SQLite', extensions:['db','sqlite','sqlite3','ld']},
      {name:'Все файлы', extensions:['*']}
    ]})
    if (!path) return
    const bytes = await readFile(path)
    const preview = await invoke('inspect_legacy', bytes)
    if (!preview.profiles && !preview.populations.length) {
      message = 'Все данные из этой базы уже есть в приложении'
      return
    }
    const details = [
      'Новых профилей — ' + preview.profiles,
      'Новых популяций — ' + preview.populations.length,
      ...preview.populations,
      '',
      'При совпадении названий разные записи получат порядковый номер.',
      'Добавить данные в текущую базу?'
    ]
    if (!await confirm(details.join('\n'), {title:'Импорт базы Lite.GL'})) return
    const added = await invoke('import_legacy', bytes)
    await onimport()
    message = 'Добавлено профилей — ' + added.profiles + ', популяций — ' + added.populations.length
  }
</script>

{#if access}
  <h3>Доступ к базе</h3>
  {#if access.role}
    <div class="actions">
      <span>{access.role==='admin'?'Администратор':'Модератор'} · 15 минут</span>
      <button disabled={busy} onclick={()=>run(async()=>{await invoke('logout');password='';confirmation=''})}>Выйти</button>
    </div>
  {:else if !access.configured}
    <p>Задайте пароль администратора, чтобы ограничить изменение базы. Модератор может редактировать профили и локусы.</p>
  {/if}
  {#if access.role!=='moderator'}
    <label>Роль <select bind:value={role} disabled={busy}>
      <option value="admin">Администратор</option>
      {#if access.moderator || access.role==='admin'}<option value="moderator">Модератор</option>{/if}
    </select></label>
    <label>{canManage?'Новый пароль':'Пароль'}<input type="password" bind:value={password} autocomplete={canManage?'new-password':'current-password'}/></label>
    {#if canManage}<label>Повторите пароль<input type="password" bind:value={confirmation} autocomplete="new-password"/></label>{/if}
    <button disabled={busy || !password} onclick={()=>run(credentials)}>{canManage?'Установить пароль':'Войти'}</button>
  {/if}
  {#if canManage}
    <h3>Резервное копирование</h3>
    <div class="actions">
      <button disabled={busy} onclick={()=>run(backup)}>Сохранить копию</button>
      <button disabled={busy} onclick={()=>run(restore)}>Восстановить</button>
    </div>
    <h3>Старая база Lite.GL</h3>
    <button disabled={busy} onclick={()=>run(importLegacy)}>Импортировать SQLite</button>
  {/if}
{/if}
{#if message}<p>{message}</p>{/if}
{#if error}<div class="error">{error}</div>{/if}
