import { invoke } from '@tauri-apps/api/core'
import { open } from '@tauri-apps/plugin-dialog'
import { readFile } from '@tauri-apps/plugin-fs'

export async function readProfiles(paths, existing = []) {
  const ids = new Set(existing.map(p => p.id))
  const items = []
  for (const path of [paths].flat()) {
    const file = path.split('/').pop()
    try {
      const bytes = await readFile(path)
      const profiles = await invoke('parse_profiles', {bytes: Array.from(bytes)})
      for (const profile of profiles) {
        if (ids.has(profile.id)) profile.id = crypto.randomUUID()
        ids.add(profile.id)
        items.push({file, profile})
      }
    } catch (error) {
      throw new Error(file + ' — ' + error)
    }
  }
  return items
}

export async function selectProfiles(existing) {
  const paths = await open({multiple:true, filters:[
    {name:'Профили', extensions:['txt','csv','mgc','exp','gm']}
  ]})
  return paths ? readProfiles(paths, existing) : []
}
