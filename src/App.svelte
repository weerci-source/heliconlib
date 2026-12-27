<script>
  import { onMount } from 'svelte'
  import { invoke } from '@tauri-apps/api/core'
  import { open, save, confirm } from '@tauri-apps/plugin-dialog'
  import { writeTextFile, writeFile } from '@tauri-apps/plugin-fs'
  import { readProfiles, selectProfiles } from './imports.js'
  import ProfileImport from './ProfileImport.svelte'
  import { FilePlus2, FolderOpen, Save, FileInput, Plus, Pencil, Trash2, Table2, Columns2,
    GitFork, Layers, Database, Users, Settings, Download, Search, X, Dna, CircleHelp,
    PanelLeft, ChevronRight, FileText, Library, ArrowRight } from '@lucide/svelte'
  import { groups } from './methods.js'
  import { getCurrentWindow } from '@tauri-apps/api/window'
  import Editor from './Editor.svelte'
  import Analysis from './Analysis.svelte'
  import Catalog from './Catalog.svelte'
  import Administration from './Administration.svelte'
  import WordTemplate from './WordTemplate.svelte'

  let catalog = $state([])
  let profiles = $state([])
  let experts = $state([])
  let selected = $state('')
  let population = $state(1)
  let pop = $derived(catalog.find(p => p.id === population))
  let active = $derived(profiles.find(p => p.id === selected))
  let project = $state('')
  let changed = $state(false)
  let search = $state('')
  let expertSearch = $state('')
  let tabs = $state(['Генотипы'])
  let tab = $state('Генотипы')
  let sidebar = $state(true)
  let draft = $state(null)
  let editingExpert = $state(false)
  let settings = $state(false)
  let administration = $state(false)
  let templates = $state(false)
  let heading = $state('')
  let signature = $state('')
  let preferences = $derived({population,minimum,mutations:mutations ?? 2,sidebar,heading,signature})
  let help = $state(false)
  let error = $state('')
  let status = $state('')
  let minimum = $state(true)
  let mutations = $state(2)
  let report = $state(null)
  let exportDialog = $state(false)
  let cardKind = $state('')
  let mapperExport = $state(false)
  let exportProfiles = $state([])
  let pending = $state([])
  let importExperts = $state(false)
  let compare = $state([])
  let colorShared = $state(true)
  let onlyDifferences = $state(false)
  let onlyMatches = $state(false)
  let matches = $state.raw({})
  let query = $state('')
  let title = $derived(project.split('/').pop() || 'Новый проект')
  let options = $derived([
    ...profiles.map(profile=>({key:'project:'+profile.id, profile, expert:false})),
    ...experts.map(profile=>({key:'expert:'+profile.id, profile, expert:true}))
  ])
  let columns = $derived(tab === 'Сравнение' ? compare.map(key=>options.find(item=>item.key===key)?.profile).filter(Boolean) : profiles)
  let markers = $derived([...new Set([...(pop?.loci.map(m => m.name) ?? []), ...columns.flatMap(p => p.loci.map(l => canonical(l.name)))])])
  let matrix = $derived(markers.filter(name => {
    if (!name.toLowerCase().includes(query.toLowerCase())) return false
    const values = columns.map(p=>locus(p,name)?.alleles)
    if (!values.some(Boolean)) return false
    if (tab !== 'Сравнение' || !onlyDifferences || columns.length < 2) return true
    const first = values[0] ?? []
    return values.some(value=>(value?.length ?? 0)!==first.length || first.some(a=>!value?.includes(a)))
  }))
  let filtered = $derived(profiles.filter(p => p.name.toLowerCase().includes(search.toLowerCase())))
  let activeMatches = $derived(new Map((matches[selected] ?? []).map(item=>[item.expert_id,item])))
  let library = $derived(experts.filter(p => p.name.toLowerCase().includes(expertSearch.trim().toLowerCase()) && (!onlyMatches || activeMatches.has(p.id))))
  let fileFilters = [{name:'Проект Lite.GL',extensions:['mgc']}]
  const relations = {
    exact:'Полное совпадение', partial:'Частичное совпадение',
    project_in_expert:'Аллели проекта входят в профиль базы',
    expert_in_project:'Аллели из базы входят в профиль проекта'
  }

  $effect(()=>{
    const current = pop
    matches = {}
    if (!current || !profiles.length || !experts.length) return
    let cancelled = false
    invoke('find_matches', {pop:current.id, profiles:$state.snapshot(profiles), experts:$state.snapshot(experts)})
      .then(result=>{ if (!cancelled) matches=result })
      .catch(e=>{ if (!cancelled) error=String(e) })
    return ()=>{ cancelled=true }
  })

  onMount(() => {
    let confirming = false
    const unsubscribe = getCurrentWindow().onCloseRequested(async event => {
      if (confirming) {
        event.preventDefault()
        return
      }
      if (!changed && !draft) return
      confirming = true
      try {
        if (!await confirm('Закрыть программу без сохранения изменений?', { title:'Lite.GL', kind:'warning' })) {
          event.preventDefault()
        }
      } catch (e) {
        event.preventDefault()
        error = String(e)
      } finally {
        confirming = false
      }
    })
    safe(loadData)
    return () => unsubscribe.then(stop => stop())
  })

  async function refreshLibrary() {
    catalog = await invoke('get_catalog')
    experts = await invoke('library')
  }

  async function loadData() {
    await refreshLibrary()
    const saved = JSON.parse(localStorage.getItem('settings') || '{}')
    if (catalog.some(p=>p.id===saved.population)) population=saved.population
    minimum = saved.minimum ?? true
    mutations = saved.mutations ?? 2
    sidebar = saved.sidebar ?? true
    heading = saved.heading ?? ''
    signature = saved.signature ?? ''
  }

  async function restoreSettings(saved) {
    localStorage.setItem('settings',JSON.stringify(saved))
    await loadData()
    report=null
    tab='Генотипы'
    tabs=[tab]
  }

  function canonical(name) {
    const key=name.toLowerCase()
    return pop?.loci.find(m=>m.name.toLowerCase()===key || m.aliases.some(a=>a.toLowerCase()===key))?.name ?? name
  }
  function locus(profile, name) {
    return profile.loci.find(l => canonical(l.name).toLowerCase() === name.toLowerCase())
  }
  function columnKey(profile) {
    return (experts.includes(profile) ? 'expert:' : 'project:') + profile.id
  }
  function matchDescription(item) {
    return relations[item.relation] + ' · Общих локусов — ' + item.common + ', одинаковых — ' + item.identical
  }
  function openMatches(profile) {
    selected = profile.id
    show('Сравнение')
    query = ''
    onlyDifferences = false
    compare = [columnKey(profile), ...matches[profile.id].slice(0,3).map(item=>'expert:'+item.expert_id)]
  }
  function changeComparison(index,key) {
    const next = compare.slice()
    if (!key) next.splice(index,1)
    else next[index] = key
    compare = next
  }
  function show(name) {
    if (name === tab) return
    if (!tabs.includes(name)) tabs.push(name)
    tab = name
    query = ''
    report = null
    if (name === 'Сравнение') {
      const first = active ? columnKey(active) : options[0]?.key
      compare = [first, ...options.map(item=>item.key).filter(key=>key!==first)].filter(Boolean).slice(0,2)
      onlyDifferences = false
    }
  }
  function close(name) {
    tabs = tabs.filter(t => t !== name)
    if (tab === name) show(tabs.at(-1))
  }
  function choose(id) {
    selected = id
    onlyMatches = false
    query = ''
    show('Генотипы')
  }
  async function safe(action) {
    error = ''
    try { await action() } catch (e) { error = String(e) }
  }
  async function canReplace() {
    return !changed || await confirm('Закрыть проект без сохранения изменений?', { title:'Lite.GL', kind:'warning' })
  }
  function replace(list, path='') {
    tabs = ['Генотипы']
    profiles = list
    project = path
    changed = false
    search = ''
    status = ''
    choose(list[0]?.id ?? '')
  }
  async function addFiles(append, toExperts=false) {
    if (append) {
      pending = await selectProfiles(toExperts ? experts : profiles)
      importExperts = toExperts
      return
    }
    const path = await open({filters:fileFilters})
    if (!path || !await canReplace()) return
    const list = (await readProfiles(path)).map(item=>item.profile)
    replace(list, path)
    status = 'Загружено профилей: ' + list.length
  }
  async function finishImport(list) {
    if (!list.length) return
    if (importExperts) {
      await invoke('import_experts',{profiles:list})
      experts = await invoke('library')
    } else {
      profiles = [...profiles,...list]
      changed = true
      choose(list[0].id)
    }
    pending = []
    status = 'Загружено профилей: ' + list.length
  }
  async function saveProject(asNew=false) {
    if (!profiles.length) return
    const path = !asNew && project || await save({defaultPath:title.endsWith('.mgc') ? title.slice(0,-4) : 'Проект',filters:fileFilters})
    if (!path) return
    const xml = await invoke('save_project',{profiles,pop:population,name:path})
    await writeTextFile(path,xml)
    project = path
    changed = false
    status = 'Проект сохранён'
  }
  function edit(profile, expert=false) {
    editingExpert = expert
    draft = profile ? $state.snapshot(profile) : {id:crypto.randomUUID(), name:'',kind:expert?1:3,loci:[]}
  }
  async function apply(profile) {
    if (editingExpert) {
      await invoke('store_expert',{profile})
      experts = await invoke('library')
    } else {
      const index = profiles.findIndex(p => p.id === profile.id)
      if (index < 0) profiles.push(profile)
      else profiles[index] = profile
      changed = true
      choose(profile.id)
    }
    draft = null
  }
  async function remove(p, expert=false) {
    if (!p || !await confirm('Удалить профиль «' + p.name + '»?',{title:'Lite.GL'})) return
    if (expert) {
      await invoke('remove_expert',{id:p.id})
      experts = await invoke('library')
      compare = compare.filter(key=>key!=='expert:'+p.id)
    } else {
      profiles = profiles.filter(item => item.id !== p.id)
      changed = true
      choose(profiles[0]?.id ?? '')
    }
  }
  function copyExpert(p) {
    profiles.push({...$state.snapshot(p), id:crypto.randomUUID()})
    changed = true
    choose(profiles.at(-1).id)
  }
  async function exportTable(format) {
    const path = await save({defaultPath:report?'Расчёт':'Генотипы', filters:[{name:format.toUpperCase(),extensions:[format]}]})
    if (!path) return
    const lines = report ? report : [['Локус',...columns.map(p => p.name)],...matrix.map(name => [name,...columns.map(p => locus(p,name)?.alleles.join(', ') ?? '')])]
    const quote = value => '"' + String(value).replaceAll('"','""') + '"'
    if (format==='gm' || format==='txt') {
      const selected = columns.filter(p=>exportProfiles.includes(columnKey(p)))
      await writeTextFile(path,await invoke('gene_mapper',{profiles:selected,full:format==='gm'}))
    }
    else if (format==='csv') await writeTextFile(path,'\ufeff'+lines.map(row => row.map(quote).join(';')).join('\r\n'))
    else {
      const rows = lines.map(row=>row.map(String))
      if (heading.trim()) rows.unshift([heading.trim()])
      if (signature.trim()) rows.push([signature.trim()])
      const bytes=await invoke('office_report',{format,rows})
      await writeFile(path,new Uint8Array(bytes))
    }
    exportDialog = false
    status = 'Таблица сохранена'
  }
  async function exportExperts() {
    const path = await save({defaultPath:'Эксперты',filters:[{name:'Эксперты',extensions:['exp']}]})
    if (path) await writeTextFile(path,await invoke('save_project',{profiles:experts,pop:population,name:path}))
  }
  async function exportCards() {
    const path = await save({defaultPath:'Карточки-'+cardKind,filters:[{name:'ZIP',extensions:['zip']}]})
    if (!path) return
    const list=columns.filter(p=>exportProfiles.includes(columnKey(p)))
    const bytes=await invoke('export_cards',{profiles:list,kind:cardKind,pop:population})
    await writeFile(path,new Uint8Array(bytes))
    exportDialog=false
    cardKind=''
    status='Экспортировано карточек: '+list.length
  }
  function keyboard(event) {
    if (draft || settings || help || pending.length || exportDialog || tab==='Локусы' || document.querySelector('dialog[open]')) return
    if (event.ctrlKey && event.key === 'f' && options.length>=2) {
      event.preventDefault()
      show('Сравнение')
    }
    if (event.ctrlKey && ['s','o','n'].includes(event.key)) {
      event.preventDefault()
      safe(() => event.key === 's' ? saveProject(event.shiftKey) : event.key === 'o' ? addFiles(false) : newProject())
    }
    if (event.key === 'Delete' && active && event.target.tagName !== 'INPUT') safe(() => remove(active))
  }
  async function newProject() {
    if (await canReplace()) replace([])
  }
</script>

<svelte:window onkeydown={keyboard}/>
{#snippet tool(Icon, label, action, disabled=false)}
  <button class="tool" title={label} {disabled} onclick={() => safe(action)}><Icon size={19}/>{label}</button>
{/snippet}
<header>
  <div class="brand"><Dna size={26}/> Lite.GL</div>
  <div class="project" title={project}>{title}{changed?' *':''}</div>
  <div class="fill"></div>
  <label class="population">Популяция
    <select bind:value={population} onchange={() => report=null}>
      {#each catalog as p}<option value={p.id}>{p.name}</option>{/each}
    </select>
  </label>
  <button class="icon" title="Настройки" onclick={() => settings=true}><Settings size={19}/></button>
  <button class="icon" title="Справка" onclick={() => help=true}><CircleHelp size={19}/></button>
</header>
<nav>
  {@render tool(FilePlus2,'Новый',newProject)}
  {@render tool(FolderOpen,'Открыть',()=>addFiles(false))}
  {@render tool(Save,'Сохранить',()=>saveProject(),!profiles.length)}
  <i></i>
  {@render tool(FileInput,'Импорт',()=>addFiles(true))}
  {@render tool(Plus,'Добавить',()=>edit(),!pop)}
  {@render tool(Pencil,'Изменить',()=>edit(active),!active)}
  {@render tool(Trash2,'Удалить',()=>remove(active),!active)}
  <i></i>
  {@render tool(Table2,'Генотипы',()=>show('Генотипы'))}
  {@render tool(Columns2,'Сравнение',()=>show('Сравнение'),options.length<2)}
  {@render tool(GitFork,'Родство',()=>show('Родство'),profiles.length<2)}
  {@render tool(Layers,'Смеси',()=>show('Смеси'),!active)}
  <i></i>
  {@render tool(Database,'Локусы',()=>show('Локусы'),!pop)}
  {@render tool(Users,'Эксперты',()=>show('Эксперты'))}
  {@render tool(Download,'Экспорт',()=>{cardKind='';mapperExport=false;exportProfiles=columns.map(columnKey);exportDialog=true}, !report && (!columns.length || !['Генотипы','Сравнение'].includes(tab)))}
</nav>
<div class="body">
  {#if sidebar}
    <aside>
      <section>
        <h3><FileText size={17}/> Профили проекта <span>{profiles.length}</span></h3>
        <div class="search"><Search size={15}/><input placeholder="Найти профиль" bind:value={search}/></div>
        <div class="list">
          {#each filtered as p (p.id)}
            <div class="profile-row">
              <button class:chosen={selected===p.id} onclick={()=>choose(p.id)} ondblclick={()=>edit(p)} title={p.name}>
                <Dna size={16}/><span>{p.name}</span><small>{p.loci.length}</small>
              </button>
              {#if matches[p.id]?.length}
                <button class="match-count" onclick={()=>openMatches(p)}
                  title={'Сравнить с профилями базы · ' + matches[p.id].map(m=>experts.find(e=>e.id===m.expert_id)?.name).join(', ')}
                  aria-label={'Совпадений для ' + p.name + ' — ' + matches[p.id].length}>
                  <Columns2 size={15}/>{matches[p.id].length}
                </button>
              {/if}
            </div>
          {:else}<p>{search?'Профили не найдены':'В проекте пока нет профилей'}</p>{/each}
        </div>
      </section>
      <section>
        <h3><Library size={17}/> Экспертные профили <span>{experts.length}</span></h3>
        <div class="search"><Search size={15}/><input placeholder="Поиск по базе" bind:value={expertSearch}/></div>
        {#if active && experts.length}<label><input type="checkbox" bind:checked={onlyMatches}/>Только совпадения ({activeMatches.size})</label>{/if}
        <div class="list">
          {#each library as p (p.id)}
            {@const match = activeMatches.get(p.id)}
            <button onclick={()=>edit(p,true)} title={match ? p.name + ' · ' + matchDescription(match) : p.name}>
              <Users size={16}/><span>{p.name}</span>
              {#if match}<small>{match.identical}/{match.common}</small>{/if}
              <ChevronRight size={14}/>
            </button>
          {:else}<p>{expertSearch || onlyMatches?'Профили не найдены':'База пуста'}</p>{/each}
        </div>
        <button class="add" onclick={()=>edit(null,true)}><Plus size={16}/>Добавить в базу</button>
      </section>
    </aside>
  {/if}
  <main>
    <div class="tabs">
      <button class="icon" title="Боковая панель" onclick={()=>sidebar=!sidebar}><PanelLeft size={17}/></button>
      {#each tabs as name}
        <div class:active={tab===name}><button onclick={()=>show(name)}>{name}</button>
          {#if name!=='Генотипы'}<button class="icon" title="Закрыть" onclick={()=>close(name)}><X size={14}/></button>{/if}
        </div>
      {/each}
    </div>
    {#if error}<div class="error">{error}<button class="icon" onclick={()=>error=''} aria-label="Закрыть"><X size={16}/></button></div>{/if}
    {#if tab==='Генотипы' && !profiles.length}
      <div class="empty">
        <div class="symbol"><Dna size={43} strokeWidth={1.5}/></div>
        <h1>Генетические профили</h1>
        <p>Откройте проект Lite.GL или загрузите таблицу генотипов.</p>
        <div class="actions">
          <button class="primary" onclick={()=>safe(()=>addFiles(false))}><FolderOpen size={18}/>Открыть проект</button>
          <button onclick={()=>safe(()=>addFiles(true))}><FileInput size={18}/>Импорт профилей</button>
        </div>
        <button class="link" disabled={!pop} onclick={()=>edit()}><Plus size={16}/>Создать профиль вручную</button>
      </div>
    {:else if tab==='Генотипы' || tab==='Сравнение'}
      <div class="subbar">
        <strong>{tab==='Сравнение'?'Сравнение профилей':'Таблица генотипов'}</strong>
        <div class="fill"></div>
        <div class="search"><Search size={15}/><input placeholder="Поиск локуса" bind:value={query}/></div>
        {#if tab==='Генотипы'}<button onclick={()=>safe(()=>saveProject(true))}>Сохранить как…</button>{/if}
      </div>
      {#if tab==='Сравнение'}
        <div class="compare-selectors">
          {#each [0,1,2,3] as index}
            <select aria-label={'Профиль ' + (index+1)} value={compare[index] ?? ''} disabled={index>compare.length}
              onchange={event=>changeComparison(index,event.currentTarget.value)}>
              <option value="">Выберите профиль</option>
              {#each options as item}
                <option value={item.key} disabled={compare.includes(item.key) && compare[index]!==item.key}>
                  {item.profile.name}{item.expert ? ' · База' : ' · Проект'}
                </option>
              {/each}
            </select>
          {/each}
        </div>
        <div class="choices">
          <label><input type="checkbox" bind:checked={colorShared}/>{colorShared?'Выделены совпадения':'Выделены отличия'}</label>
          <label><input type="checkbox" bind:checked={onlyDifferences} disabled={columns.length<2}/>Только различия</label>
          <div class="fill"></div>
          <small>{matrix.length} локусов</small>
        </div>
      {/if}
      <div class="scroll"><table>
        <thead><tr><th>Локус</th>{#each columns as p}
          {@const expert=experts.includes(p)}
          {@const match=expert && compare.includes('project:'+selected) ? activeMatches.get(p.id) : null}
          <th class:focus={!expert && selected===p.id}>
            <button onclick={()=>edit(p,expert)}>{p.name}</button>
            {#if match}<small class="match-detail">{matchDescription(match)}</small>{/if}
          </th>
        {/each}</tr></thead>
        <tbody>
        {#each matrix as name}
          {@const values=columns.map(p=>locus(p,name)?.alleles)}
          <tr><th>{name}</th>
            {#each values as a,i}
              <td class:focus={tab==='Генотипы' && selected===columns[i].id}>
                {#each a ?? [] as allele, j}
                  {#if j} · {/if}
                  {@const shared=values.filter(v=>v?.includes(allele)).length>1}
                  <span class:match={tab==='Сравнение' && shared && colorShared} class:diff={tab==='Сравнение' && columns.length>1 && !shared && !colorShared}>{allele}</span>
                {:else}—{/each}
              </td>
            {/each}
          </tr>
        {/each}
        </tbody>
      </table></div>
    {:else if tab==='Локусы' && pop}
      <Catalog bind:catalog bind:population {safe}/>
    {:else if tab==='Эксперты'}
      <div class="subbar"><strong>Экспертные профили</strong><div class="fill"></div>
        <button onclick={()=>safe(()=>addFiles(true,true))}>Импорт</button>
        <button disabled={!experts.length} onclick={()=>safe(exportExperts)}>Экспорт .exp</button>
        <button onclick={()=>edit(null,true)}><Plus size={16}/>Добавить</button>
        <button disabled={!active} onclick={()=>safe(()=>invoke('store_expert',{profile:{...active,kind:1}}).then(async()=>experts=await invoke('library')))}>Сохранить выбранный профиль</button></div>
      <div class="scroll"><table><thead><tr><th>Название</th><th>Тип</th><th>Локусы</th><th>Действия</th></tr></thead>
      <tbody>{#each library as p}<tr><th>{p.name}</th><td>{({1:'Экспертный',2:'Контрольный',3:'Профиль'})[p.kind] ?? '—'}</td><td>{p.loci.length}</td><td class="actions">
        <button onclick={()=>copyExpert(p)}><ArrowRight size={15}/>В проект</button>
        <button onclick={()=>edit(p,true)}>Изменить</button>
        <button onclick={()=>safe(()=>remove(p,true))}>Удалить</button>
      </td></tr>{/each}</tbody></table></div>
    {:else if groups[tab]}
      {#key tab}
        <Analysis {tab} {profiles} {selected} {population} {minimum} {mutations} bind:report/>
      {/key}
    {/if}
  </main>
</div>
<footer><span class="dot"></span>{status || 'Готово'}<div class="fill"></div>{profiles.length} профилей <b></b> {pop?.name || '—'} <b></b> Lite.GL · Linux</footer>

{#if pending.length}
  <ProfileImport items={pending} oncancel={()=>pending=[]} onselect={finishImport}/>
{/if}
{#if exportDialog}
  <div class="overlay"><div class="dialog compact" role="dialog" aria-modal="true">
    {#if cardKind || mapperExport}
      <h2>{mapperExport?'Экспорт в GeneMapper':'Карточки '+cardKind}</h2>
      {#if cardKind}
        <label>Тип <select bind:value={cardKind}><option>ИКЛ</option><option>ДНК</option><option>ИК2</option></select></label>
      {/if}
      <div class="actions">
        <button onclick={()=>exportProfiles=columns.map(columnKey)}>Все</button>
        <button onclick={()=>exportProfiles=[]}>Снять выбор</button>
      </div>
      <div class="scroll">
        {#each columns as p}
          <label class="selection"><input type="checkbox" value={columnKey(p)} bind:group={exportProfiles}/>{p.name}</label>
        {/each}
      </div>
      {#if mapperExport}
        <button class="primary" disabled={!exportProfiles.length} onclick={()=>safe(()=>exportTable('gm'))}>Сохранить .gm</button>
        <button disabled={!exportProfiles.length} onclick={()=>safe(()=>exportTable('txt'))}>Сохранить .txt</button>
      {:else}
        <button class="primary" disabled={!exportProfiles.length} onclick={()=>safe(exportCards)}>Сохранить архив ZIP</button>
      {/if}
      <button onclick={()=>{cardKind='';mapperExport=false}}>Назад</button>
    {:else}
    <h2>Экспорт {report?'расчёта':'генотипов'}</h2>
    {#each ['docx','xlsx','csv'] as format}
      <button onclick={()=>safe(()=>exportTable(format))}>{({docx:'Word',xlsx:'Excel',csv:'Таблица'})[format]} · .{format}</button>
    {/each}
    {#if !report}
      <button onclick={()=>mapperExport=true}>GeneMapper · .gm / .txt</button>
      <button onclick={()=>cardKind='ДНК'}>Карточки ИКЛ, ИК2 и ДНК</button>
    {/if}
    {/if}
    {#if error}<div class="error">{error}</div>{/if}
    <button onclick={()=>exportDialog=false}>Отмена</button>
  </div></div>
{/if}
{#if draft && pop}
  <Editor profile={draft} {pop} expert={editingExpert} oncancel={()=>draft=null} onapply={p=>safe(()=>apply(p))}/>
{/if}
{#if settings || help}
  <div class="overlay"><div class="dialog compact" role="dialog" aria-modal="true">
    <h2>{help?'Справка':'Настройки'}</h2>
    {#if help}
      <p>Откройте проект .mgc или импортируйте таблицу TXT / CSV со столбцами Sample Name, Marker и Allele 1, Allele 2 …</p>
      <p>Двойной щелчок по профилю открывает редактор. Для анализа выберите «Родство» или «Смеси» и назначьте участников.</p>
      <p>Ctrl+O — открыть, Ctrl+S — сохранить, Ctrl+Shift+S — сохранить как, Ctrl+N — новый проект, Ctrl+F — сравнить профили.</p>
    {:else}
      <div class="actions">
        <button class:primary={!administration && !templates} onclick={()=>{administration=false;templates=false}}>Расчёты</button>
        <button class:primary={templates} onclick={()=>{templates=true;administration=false}}>Отчёты</button>
        <button class:primary={administration} onclick={()=>{administration=true;templates=false}}>База и доступ</button>
      </div>
      {#if administration}
        <Administration settings={preferences} onrestore={restoreSettings} onimport={refreshLibrary}/>
      {:else if templates}
        <label>Заголовок <input bind:value={heading} placeholder="Название учреждения"/></label>
        <label>Подпись <input bind:value={signature} placeholder="Эксперт, должность"/></label>
        <p>Поля добавляются в начало и конец отчёта Word или Excel.</p>
        <WordTemplate/>
      {:else}
      <label><input type="checkbox" bind:checked={minimum}/> Учитывать минимальную частоту аллеля</label>
      <label>Допустимое число мутаций <input type="number" min="0" max="39" bind:value={mutations}/></label>
      {/if}
    {/if}
    <div class="actions"><button class="primary" onclick={()=>{
      if (settings) localStorage.setItem('settings',JSON.stringify(preferences))
      settings=false;help=false
    }}>Закрыть</button></div>
  </div></div>
{/if}
