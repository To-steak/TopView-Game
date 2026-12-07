# TopView Game
[![TopView Game 트레일러](Docs/Image/YouTube_Thumbnail.png)](https://youtu.be/7fyoxN1xmZw)

> [!IMPORTANT]
> 적을 물리치고 강화를 하며 최종적으로 보스를 쓰러뜨리는 탑다운 액션 게임을 기획하고 Claude Code와 함께 작업하였습니다.
> 2026년 8월에 올려 두고 멈췄던 프로젝트를, 10월 30일부터 Claude Code와 ECS 방식으로 다시 짜서 11월 12일 1.0.0을 출시했습니다.

<img src="Docs/Image/smart_display_24dp_FF6666_FILL0_wght400_GRAD0_opsz24.svg" align="absmiddle"> [TopView Game 트레일러 영상 보러가기 - YouTube](https://youtu.be/7fyoxN1xmZw)

<img src="Docs/Image/smart_display_24dp_FF6666_FILL0_wght400_GRAD0_opsz24.svg" align="absmiddle"> [TopView Game 플레이 영상 보러가기 - YouTube](https://youtu.be/7VS9hrIHz_A)

<img src="Docs/Image/download_24dp_8B949E_FILL0_wght400_GRAD0_opsz24.svg" align="absmiddle"> [다운로드 (Release)](https://github.com/To-steak/TopView-Game/releases)

<img src="Docs/Image/history_24dp_C0C0C0_FILL0_wght400_GRAD0_opsz24.svg" align="absmiddle"> [개발 과정과 기술 문서 보러가기 - GitHub Pages](https://to-steak.github.io/portfolio/TopView-Game.html)


**Engine**  
![Unity](https://img.shields.io/badge/Unity-6000.3-000000?style=flat-square&logo=unity&logoColor=white)
![URP](https://img.shields.io/badge/URP-000000?style=flat-square&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-512BD4?style=flat-square&logo=dotnet&logoColor=white)

**AI**  
![Claude Code](https://img.shields.io/badge/Claude_Code-D97757?style=flat-square&logo=claude&logoColor=white)
![Unity CLI](https://img.shields.io/badge/Unity_CLI-000000?style=flat-square&logo=unity&logoColor=white)

**Verification**  
![Roslyn Analyzer](https://img.shields.io/badge/Roslyn_Analyzer-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![Unity Test Framework](https://img.shields.io/badge/Unity_Test_Framework-000000?style=flat-square&logo=unity&logoColor=white)
![GitHub Issues](https://img.shields.io/badge/GitHub_Issues-181717?style=flat-square&logo=github&logoColor=white)


## <a href="#-실행-방법"><img src="Docs/Image/sports_esports_24dp_C0C0C0_FILL0_wght400_GRAD0_opsz24.svg" align="absmiddle"></a> 실행 방법
![이동, 점프, 카메라 회전, 달리기를 하는 플레이 장면](Docs/Image/Gameplay.gif)

> 이동, 달리기, 점프, 카메라 회전을 하는 플레이 장면.

**플레이** (Windows, macOS, Linux)
1. [Release](https://github.com/To-steak/TopView-Game/releases/latest)에서 운영체제와 사양에 맞는 파일을 받아 압축을 풉니다. 고사양은 `high`, 저사양은 `Low` 파일입니다.

   | 운영체제 | 고사양 (high) | 저사양 (Low) |
   |---|---|---|
   | Windows | `TopView_Game_high-win-intel64.zip` | `TopView_Game_Low-win-intel-64.zip` |
   | macOS(Apple Silicon, Intel) | `TopView_Game_high-mac-applesilicon-intel64.zip` | `TopView_Game_Low-mac-applesilicon-intel64bit.zip` |
   | Linux(x86_64) | `TopView_Game_high-linux-x86_64.zip` | `TopView_Game_Low-linux-x86_64.zip` |

2. 압축을 푼 폴더의 실행 파일을 엽니다.

**조작**

| 키 | 동작 |
|---|---|
| W A S D | 이동 |
| Left Shift (누르는 동안) | 달리기 |
| Space | 점프 |
| 마우스 이동 | 조준 |
| 마우스 왼쪽 | 공격 |
| 마우스 오른쪽 | 회피 |
| 1 ~ 4 | 무기 바꾸기 |
| R | 재장전 |
| X | 투척 조준, 재장전 취소 |
| Q / E | 카메라 회전 |
| Tab | 강화 |
| Esc | 일시정지 |

## <a href="#-license"><img src="Docs/Image/license_24dp_C0C0C0_FILL0_wght400_GRAD0_opsz24.svg" align="absmiddle"></a> License
프로젝트에 사용한 외부 에셋과 라이선스입니다. 저장소에 넣지 않은 에셋의 라이선스 파일은 [`Docs/License/`](/Docs/License/)에 복사해 두었습니다.

**CC0 (저장소에 포함)**

[`Project/Assets/CC0/`](/Project/Assets/CC0/)에 있고, 폴더마다 라이선스 파일이 함께 있습니다.
- Kenney: [Nature Kit](/Project/Assets/CC0/Nature%20Kit%20%282.1%29/License.txt), [Crosshair Pack](/Project/Assets/CC0/kenney_crosshair-pack/License.txt), [Cursor Pixel Pack](/Project/Assets/CC0/kenney_cursor-pixel-pack/License.txt), [Input Prompts](/Project/Assets/CC0/kenney_input-prompts_1.5/License.txt), [Interface Sounds](/Project/Assets/CC0/kenney_interface-sounds/License.txt), [UI Pack - Pixel Adventure](/Project/Assets/CC0/kenney_ui-pack-pixel-adventure/License.txt) - [kenney.nl](https://www.kenney.nl)
- Quaternius: [Ultimate Nature Pack](/Project/Assets/CC0/Ultimate%20Nature%20Pack%20by%20Quaternius/License.txt)

**Unity Asset Store (저장소에 포함하지 않음)**

[Unity Asset Store Terms of Service and EULA](https://unity.com/legal/as-terms)를 따릅니다.
- [Quarter View 3D Action Assets Pack](https://assetstore.unity.com/packages/3d/characters/quarter-view-3d-action-assets-pack-188720) - [Goldmetal](https://assetstore.unity.com/publishers/52011)
- [Super Simple Sky](https://assetstore.unity.com/packages/2d/textures-materials/sky/super-simple-sky-dynamic-procedural-skybox-shader-day-night-cycl-210177) - [OccaSoftware](https://assetstore.unity.com/publishers/52431) ([라이선스](/Docs/License/SuperSimpleSkybox/LICENSE.md))
- [The 8-bit Jukebox Lite](https://assetstore.unity.com/packages/p/the-8-bit-jukebox-lite-music-pack-70436) - [Cyberleaf Studio](https://assetstore.unity.com/publishers/963), 작곡 Andrea Baroni ([andreabaroni.com](https://andreabaroni.com))
- [Free Weapon Sound Effects](https://assetstore.unity.com/packages/audio/sound-fx/weapons/free-weapon-sound-effects-388474) - [SoundLab_1](https://assetstore.unity.com/publishers/26808)
- [Shooting Sound](https://assetstore.unity.com/packages/audio/sound-fx/shooting-sound-177096) - [B.G.M](https://assetstore.unity.com/publishers/9381) ([라이선스](/Docs/License/ShootingSound/ReadMe.txt))

**그 밖의 에셋 (저장소에 포함하지 않음)**
- [DNFBitBit 폰트](https://df.nexon.com/data/font/dnfbitbit) - NEOPLE Inc., SIL Open Font License 1.1 ([라이선스](/Docs/License/DNFBitBit/OFL.txt))
- 효과음 - [효과음 라보(効果音ラボ)](https://soundeffect-lab.info/), 사이트 이용 약관을 따릅니다
