# Agent notes

Project-specific guidance for coding agents working in this repo.

## Git 提交

- 使用者說「自動提交」或「提交」時，將目前工作區的變更提交到目前分支。
- 使用者說「自動提交至 https://github.com/goldshoot0720/fengbroaisupabase」、「提交至」該網址，或在提交指令中附上該網址時，提交後自動推送到該儲存庫的 `origin/main`。純文字網址與 Markdown 連結都適用。
- 使用者稍後說「推上」、「推上去」或「推上 GitHub」時，將已提交的變更推送到同一遠端。
- 推送前確認 `origin` 指向上述儲存庫。若工作區沒有變更，略過建立提交，仍推送尚未同步的提交。推送後核對遠端 `main` 的提交雜湊並回報結果。

## Agent skills

Installed under `.agents/skills/`:

- **Matt Pocock skills** (`mattpocock/skills`) — engineering workflow: grill, TDD, implement, triage, architecture, etc.
- **Impeccable** (`impeccable.style`) — design skill with 23 commands (`/impeccable init|polish|audit|…`)

### Issue tracker

GitHub Issues on `goldshoot0720/fengbroaisupabase` via the `gh` CLI. See `docs/agents/issue-tracker.md`.

### Triage labels

Default five-role labels: `needs-triage`, `needs-info`, `ready-for-agent`, `ready-for-human`, `wontfix`. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context layout: root `CONTEXT.md` + `docs/adr/`. See `docs/agents/domain.md`.

## 介面設計參考

新建網頁、改版既有介面或檢視 UI 設計時，自動讀取本機的 Hallmark 技能（`~/.agents/skills/hallmark/SKILL.md`），作為設計與驗收參考。依任務範圍及專案既有設計系統，檢查視覺層級、主要操作、桌面與手機排版，以及觸控和鍵盤操作。[Hallmark 來源](https://github.com/Nutlope/hallmark)

### Design context (Impeccable)

- `PRODUCT.md` — product register, users, voice (initialized)
- `DESIGN.md` — visual system tokens/components (documented from `variables.css`)
- Live config: `.impeccable/live/config.json` (Nuxt `app/app.vue`)
- Hook consent: `.impeccable/config.local.json`

## 工程技能參考

規劃需求、撰寫規格、實作、除錯、測試、重構或審查變更時，依目前任務自動選讀相符的 AI Hero 技能。優先讀取本機 `~/.agents/skills/<技能名稱>/SKILL.md`，其他開發環境可使用專案的 `.agents/skills/`。需要確認用途時查閱 [AI Hero 技能目錄](https://www.aihero.dev/skills)。

## Domain context

See `CONTEXT.md` for bank workflow, notifications, and shared module ownership rules. Prefer those module boundaries when editing.
