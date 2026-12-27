#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "$0")/.."
repository=weerci-source/heliconlib
version=$(node -p "require('./src-tauri/tauri.conf.json').version")
tag="v$version"
architecture=$(dpkg --print-architecture)
package="Lite.GL_${version}_${architecture}.deb"
output="out/release/$tag"

fail() {
    echo "$*" >&2
    exit 1
}

build() {
    local commit
    commit=$(git rev-parse HEAD)
    if [[ -n $(git status --porcelain) ]]; then
        commit=uncommitted
    fi
    if [[ ! -x node_modules/.bin/tauri ]]; then
        npm ci --prefer-offline --no-audit --no-fund
    fi
    cargo test --locked --manifest-path src-tauri/Cargo.toml
    npm run tauri build -- --ci --bundles deb -- --locked

    local bundle="src-tauri/target/release/bundle/deb/$package"
    [[ -f $bundle ]] || fail "Пакет не найден по пути $bundle"
    [[ $(dpkg-deb -f "$bundle" Version) == "$version" ]] || fail "Версия пакета не совпадает с версией приложения"
    [[ $(dpkg-deb -f "$bundle" Architecture) == "$architecture" ]] || fail "Архитектура пакета не совпадает с архитектурой системы"
    mkdir -p "$output"
    cp "$bundle" "$output/$package"
    (
        cd "$output"
        sha256sum "$package" > "$package.sha256"
        printf '%s\n' "$commit" > "$package.commit"
    )
    echo "Релиз собран в $output/$package"
    if [[ $commit == uncommitted ]]; then
        echo "Для публикации зафиксируйте изменения в Git и повторите сборку."
    fi
}

publish() {
    [[ -f $output/$package && -f $output/$package.sha256 && -f $output/$package.commit ]] \
        || fail "Сначала выполните задачу сборки релиза $tag"
    local commit
    commit=$(<"$output/$package.commit")
    [[ $commit == "$(git rev-parse HEAD)" ]] || fail "Соберите релиз заново из текущего коммита"
    (
        cd "$output"
        sha256sum --check "$package.sha256"
    )
    echo "Релиз $tag для $repository из коммита $commit"
    echo "Файлы $output/$package и $output/$package.sha256"
    if [[ ${1:-} == --dry-run ]]; then
        return
    fi

    export PATH="$PATH:$PWD/out/tools"
    command -v gh >/dev/null || fail "Установите GitHub CLI (gh)"
    if ! gh auth status --hostname github.com >/dev/null 2>&1; then
        gh auth login --hostname github.com --web
    fi
    gh api "repos/$repository/commits/$commit" --silent
    local tagged_commit
    tagged_commit=$(gh api "repos/$repository/git/matching-refs/tags/$tag" \
        --jq ".[] | select(.ref == \"refs/tags/$tag\") | .object.sha")
    [[ -z $tagged_commit || $tagged_commit == "$commit" ]] \
        || fail "Тег $tag уже указывает на другой объект в GitHub"
    gh release create "$tag" "$output/$package" "$output/$package.sha256" \
        --repo "$repository" --target "$commit" --title "Lite.GL $version" --generate-notes
}

case "${1:-}" in
    build) build ;;
    publish) publish "${2:-}" ;;
    *) fail "Используйте bash scripts/release.sh build или bash scripts/release.sh publish [--dry-run]" ;;
esac
