# vnavmesh（繁中服移植版）

自動移動角色並避開障礙物。多數人安裝它，是因為 AutoDuty、Ice's Cosmic Exploration 等插件需要它來尋路。

這是 [awgil/ffxiv_navmesh](https://github.com/awgil/ffxiv_navmesh) 的非官方移植版，供繁體中文版 FFXIV 使用。所有插件的安裝方式和說明請看[插件總覽](https://github.com/lilasrepo/DalamudPlugins#readme)。

## 功能

- 自動走路或飛行到指定地點
- 提供尋路功能給其他插件使用

## 安裝

1. 在遊戲內輸入 `/xlsettings`，切到「實驗性功能」分頁。
2. 在「自訂插件存放庫」貼上下面的網址，按 **+**，再儲存。

   ```
   https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json
   ```

3. 輸入 `/xlplugins`，搜尋 **vnavmesh** 並安裝。

## 使用方式

安裝後不需要設定，其他插件會自動使用它。第一次進入某個區域時要先建立導航資料，請稍等一下。

| 指令 | 說明 |
|---|---|
| `/vnav moveflag` | 走到地圖旗標 |
| `/vnav flyflag` | 飛到地圖旗標 |
| `/vnav movetarget` | 走到目前選取的目標 |
| `/vnav stop` | 停止移動 |
| `/vnav rebuild` | 重建目前區域的導航資料（尋路異常時使用） |
| `/vnav` | 開啟除錯視窗 |

**注意**：已停止更新，API14 改版時會從這個存放庫移除，請改用 [MappingTheRealm](https://github.com/lilasrepo/MappingTheRealm)。如果你使用 Ice's Cosmic Exploration，或 Boss Mod 的自動障礙地圖，請先保留 vnavmesh。

## 問題回報

請到 [DalamudPlugins 的 Issues](https://github.com/lilasrepo/DalamudPlugins/issues) 回報，**不要回報給原作者**。

## 原作者與授權

- 原作者：veyn
- 原始 repo：[awgil/ffxiv_navmesh](https://github.com/awgil/ffxiv_navmesh)
- 授權依原始 repo 為準，著作權屬於原作者。
- 使用第三方插件可能違反遊戲規範，請自行評估並承擔風險。

---

**English**: Unofficial port of [awgil/ffxiv_navmesh](https://github.com/awgil/ffxiv_navmesh) for the Traditional Chinese FFXIV client. All original work belongs to its authors. Please report problems with this port [here](https://github.com/lilasrepo/DalamudPlugins/issues), not to the original authors.
