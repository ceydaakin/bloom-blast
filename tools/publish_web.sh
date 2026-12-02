#!/usr/bin/env bash
# Publishes Builds/Web (from ProjectBuilder.BuildWeb) to the gh-pages branch, which GitHub Pages
# serves at https://ceydaakin.github.io/bloom-blast/. The build uses gzip with decompression
# fallback, so Pages needs no server headers.
#
# Usage: tools/publish_web.sh   (after: Unity -batchmode -quit -projectPath . -executeMethod BlastPuzzle.Editor.ProjectBuilder.BuildWeb)
set -euo pipefail

root="$(git rev-parse --show-toplevel)"
build="$root/Builds/Web"
[[ -f "$build/index.html" ]] || { echo "No web build at $build. Run ProjectBuilder.BuildWeb first." >&2; exit 1; }

source_commit="$(git -C "$root" rev-parse --short HEAD)"
site="$(mktemp -d)"
trap 'git -C "$root" worktree remove --force "$site" >/dev/null 2>&1 || true' EXIT

git -C "$root" fetch -q origin gh-pages
git -C "$root" worktree add -q "$site" origin/gh-pages
git -C "$site" rm -rq --ignore-unmatch .
cp -R "$build/." "$site/"
touch "$site/.nojekyll"   # serve Unity's folders as they are, no Jekyll processing
# A page title for people, not "Unity Web Player | Bloom Blast".
sed -i.bak 's#<title>[^<]*</title>#<title>Bloom Blast: play in your browser</title>#' "$site/index.html"
rm -f "$site/index.html.bak"

git -C "$site" add -A
if git -C "$site" diff --cached --quiet; then
  echo "gh-pages is already up to date."
  exit 0
fi
git -C "$site" commit -q -m "Bloom Blast web demo (WebGL build of $source_commit)"
git -C "$site" push -q origin HEAD:gh-pages
echo "Published $source_commit to https://ceydaakin.github.io/bloom-blast/"
