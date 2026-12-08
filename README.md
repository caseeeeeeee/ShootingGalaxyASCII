# Shooting Galaxy ASCII

C# Windows Forms로 만든 세로 스크롤 슈팅 게임의 **문자 그래픽(ASCII 아트) 버전**입니다.
기체, 적, 보스, 탄, 폭발, 배경의 별과 달까지 모두 글자로 그립니다.

## 바로 플레이
- 🌐 **브라우저에서 플레이**: https://caseeeeeeee.github.io/ShootingGalaxyASCII/
- 💾 **Windows 실행파일 다운로드**: [Releases](https://github.com/caseeeeeeee/ShootingGalaxyASCII/releases/latest)에서 `ShootingGalaxyASCII-win-x64.zip`을 받아 압축을 풀고 `ShootingGalaxyASCII.exe`를 실행하세요. .NET을 설치하지 않아도 됩니다.
  - 처음 실행할 때 Windows SmartScreen 경고가 뜨면 **추가 정보 → 실행**을 누르세요.

## 조작
| 키 | 동작 |
|---|---|
| ← → ↑ ↓ | 이동 |
| Space | 공격 |
| Enter | 시작 / 재시작 |
| R | 메인 화면 |
| Q | 종료 |

## 게임 규칙
- 목숨 3개(`<3`), 맞으면 잠깐 깜빡이며 무적
- 일반 적 4종: Sway `/\(oo)/\`, Spread `\=V=/`, Curve `>(o)<`, Turret `(-@-)`
- 5000점 또는 90초가 지나면 WARNING 후 보스 등장, 체력에 따라 3페이즈로 패턴 변화
- 보스를 쓰러뜨리면 **GAME CLEAR!** 화면과 함께 게임 종료
- 검은 바탕에 별 문자와 달이 끝없이 흐르는 배경

## 소스에서 실행
.NET 10 SDK가 필요합니다. Visual Studio 2026에서 `ShootingGalaxyASCII.sln`을 열고 F5로 실행하거나, 다음을 실행합니다.

```
dotnet run --project ShootingGalaxyASCII
```

웹 버전 코드는 [`docs/index.html`](docs/index.html)에 있습니다.
원래 그래픽 버전: https://github.com/caseeeeeeee/ShootingGalaxy
