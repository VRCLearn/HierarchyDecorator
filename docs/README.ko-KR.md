<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="../Packages/com.vrclearn.hierarchydecorator/Documentation~/UnityDecorator.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a> &nbsp; · &nbsp; <a href="README.ja-JP.md">日本語</a> &nbsp; · &nbsp; <strong>한국어</strong> &nbsp; · &nbsp; <a href="README.zh-CN.md">简体中文</a> &nbsp; · &nbsp; <a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/demos/ko-KR/hierarchy.svg" width="100%" alt="Unity 계층 창에 북마크, 계층별 색상, 컴포넌트 아이콘을 추가하는 HierarchyDecorator"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/HierarchyDecorator/"><img src="assets/buttons/ko-KR/vpm.svg" alt="VPM으로 설치"></a>
  <a href="https://github.com/VRCLearn/HierarchyDecorator/releases/latest"><img src="assets/buttons/ko-KR/download.svg" alt=".unitypackage 다운로드"></a>
  <a href="#install-via-git"><img src="assets/buttons/ko-KR/upm.svg" alt="Git으로 설치"></a>
</p>

<p align="center">Unity 2022.3+ &nbsp; · &nbsp; 에디터 전용 &nbsp; · &nbsp; <a href="#installation">설치</a> &nbsp; · &nbsp; <a href="#usage">사용 안내</a></p>

## 주요 기능

### 오브젝트 북마크

오브젝트를 위쪽 바에 드래그해 북마크에 추가하세요. 북마크를 클릭하면 접힌 계층 안에 있는 오브젝트도 선택되고 강조 표시됩니다. 드래그해서 순서를 바꾸거나 마우스 가운데 버튼을 눌러 북마크를 삭제할 수 있습니다. **즐겨찾기 이름 표시**를 켜면 아이콘 옆에 이름이 나타납니다.

<p align="center"><img src="assets/demos/bookmark.svg" alt="오브젝트를 위쪽 바에 드래그한 후 북마크를 클릭해 선택하는 모습"></p>

### 행 색상과 오브젝트 아이콘

**Alt 키를 누른 채 행을 클릭**하거나 오브젝트 아이콘을 클릭하면 팔레트가 열립니다. 색상에 마우스를 올려 미리 볼 수 있습니다. **클릭**하면 해당 행에만, **Alt 키를 누른 채 클릭**하면 모든 하위 오브젝트에도 색상이 적용됩니다.

행 색상은 개인 설정에 저장됩니다. 같은 팔레트에서 오브젝트 아이콘을 지정하면 Unity 오브젝트 자체가 변경됩니다.

<p align="center"><img src="assets/demos/ko-KR/color.svg" alt="한 행에만 색상을 적용한 경우와 하위 계층까지 적용한 경우 비교"></p>

### 컴포넌트 조작과 플로팅 인스펙터

활성화 체크박스가 있는 컴포넌트는 **아이콘을 클릭**해 켜거나 끌 수 있습니다. **Alt 키를 누른 채 클릭**하면 현재 선택을 유지하면서 인스펙터를 열 수 있습니다. 핀을 누르면 창이 고정됩니다. 개별 컴포넌트 아이콘을 우클릭하면 Unity 컨텍스트 메뉴가 열립니다.

<p align="center"><img src="assets/demos/ko-KR/inspect.svg" alt="선택을 유지한 채 계층 창 옆에 열린 컴포넌트 인스펙터"></p>

<a id="installation" name="installation"></a>

## 설치

**Unity 2022.3 이상**이 필요합니다. 프로젝트마다 한 번만 설치하세요. 에디터에서만 실행됩니다.

<a id="install-via-git" name="install-via-git"></a>

### Git으로 설치

Package Manager에서 **Add package from git URL**을 선택하고 아래 URL을 입력하세요. 특정 버전을 고정하려면 끝에 `#`과 [릴리스 태그](https://github.com/VRCLearn/HierarchyDecorator/releases)를 붙이세요.

```text
https://github.com/VRCLearn/HierarchyDecorator.git?path=/Packages/com.vrclearn.hierarchydecorator
```

로컬에 소스가 있다면 **Add package from disk**를 선택한 다음 `Packages/com.vrclearn.hierarchydecorator/package.json`을 지정하세요.

### VPM & UnityPackage

**VCC 또는 ALCOMD3를 사용하시나요?** [VPM 저장소를 추가](https://vrclearn.github.io/HierarchyDecorator/)한 다음 프로젝트에 **HierarchyDecorator**를 설치하세요. VPM이 [VRCIcons](https://github.com/VRCLearn/VRCIcons) 1.0.0 이상도 함께 설치합니다.

<details>
<summary><strong>VPM 저장소 직접 추가</strong></summary>

다음 URL을 패키지 관리자에 붙여 넣으세요.

```text
https://vrclearn.github.io/HierarchyDecorator/index.json
```

</details>

<details>
<summary><strong>UnityPackage 직접 다운로드</strong></summary>

[최신 릴리스](https://github.com/VRCLearn/HierarchyDecorator/releases/latest)에서 `.unitypackage`를 내려받아 Unity로 임포트하세요. 파일은 `Assets/VRCLearn/HierarchyDecorator`에 설치됩니다.

</details>

**UPM과 UnityPackage**는 VPM 종속 패키지를 설치하지 않습니다. 다른 Decorator 패키지나 VRCIcons 없이도 사용할 수 있습니다.

<a id="usage" name="usage"></a>

## 사용 안내

**Tools → UnityDecorator → HierarchyDecorator → Settings**를 열거나 Preferences에서 **UnityDecorator → HierarchyDecorator**를 선택하세요.

**개인 설정과 오브젝트 변경**　행 색상과 북마크는 사용자 설정에 저장됩니다. Unity 오브젝트 아이콘, 활성 상태, 컴포넌트, 태그 또는 레이어를 수정하면 오브젝트 자체가 변경됩니다. Unity의 실행 취소로 되돌릴 수 있습니다.

<details>
<summary><strong>탐색 · 북마크, 검색, 접기, 씬 전환</strong></summary>

- **씬 오브젝트를 위쪽 바에 드래그**하면 북마크에 추가됩니다. 여러 개를 한꺼번에 추가하거나 북마크를 드래그해 순서를 바꿀 수 있습니다. 클릭하면 대상이 선택되고 강조 표시됩니다. 우클릭하면 ‘맨 앞으로 이동’ 등의 메뉴가 열리고 가운데 버튼을 누르면 북마크가 삭제됩니다. 추가, 순서 변경, 삭제는 실행 취소와 다시 실행을 지원합니다. 북마크를 삭제해도 오브젝트는 남습니다.
- **창이 좁은가요?** **»** 메뉴를 열어 북마크를 필터링하세요. 닫힌 씬의 오브젝트도 목록에 남아 있으며 씬을 다시 열면 사용할 수 있습니다. 아직 저장하지 않은 씬의 북마크는 위치를 유지하다가 씬을 처음 저장할 때 디스크에 기록됩니다. 저장하지 않고 닫으면 임시 북마크가 사라집니다.
- **돋보기를 클릭**하면 기본 계층 검색을 사용할 수 있습니다. Esc를 누르면 도구 모음으로 돌아갑니다. 기본 생성 버튼은 왼쪽에 유지됩니다.
- **접기 버튼을 클릭**하면 선택한 오브젝트와 바로 아래 자식이 보이고 상위 경로는 열린 채로 유지됩니다. 같은 씬의 다른 가지는 접힙니다. 프리팹 모드에서도 사용할 수 있습니다. **더블클릭**하면 로드된 모든 씬의 루트만 표시됩니다.
- **씬 이름을 클릭**해 프로젝트의 씬을 검색하세요. 자주 쓰는 씬에 별표를 달면 상단에 고정됩니다. 이미 로드한 씬을 선택하면 활성화됩니다. 새 씬을 선택하면 원래 씬을 교체하며 저장하지 않은 변경 사항이 있으면 확인을 요청합니다. 다른 씬은 열린 상태를 유지합니다.

</details>

<details>
<summary><strong>정리 · 색상, 아이콘, 제목, 계층 안내선</strong></summary>

**오브젝트 아이콘을 클릭**하거나 **Alt 키를 누른 채 행을 클릭**하면 팔레트가 열립니다. 색상에 마우스를 올려 미리 보고 클릭해 적용하세요. Alt 키를 누른 채 선택하면 하위 오브젝트 전체에 적용됩니다. 중첩된 영역에는 들여쓰기 깊이별로 색 띠가 남습니다.

**+** 버튼으로 색상을 추가하거나 프로젝트의 텍스처를 선택하세요. **모양 → 팔레트**에서 사용자 지정 색상 견본을 내보내거나 가져올 수 있습니다. 팔레트에는 색상 값과 텍스처 GUID가 저장됩니다. 가져올 프로젝트에 같은 GUID를 가진 텍스처가 있어야 합니다.

#### 자동 제목

오브젝트 이름 앞에 접두사와 공백을 넣으세요. 규칙은 화면에 표시되는 문구만 바꾸며 실제 이름은 유지합니다.

| 예시 | 기본 표시 |
| --- | --- |
| `= Environment` | 가운데 정렬 제목 |
| `- Lighting` | 왼쪽 정렬 부제목 |
| `+ Audio` | 가운데 정렬 강조 제목 |

**모양 → 제목 스타일**에서 규칙을 드래그해 순서를 바꾸거나 편집 및 비활성화할 수 있습니다. 꾸민 행에 태그, 레이어, 컴포넌트 아이콘을 표시할지도 선택하세요. 처음 일치한 규칙이 적용됩니다. 고정 접두사 뒤에 공백을 필수로 지정하거나 생략할 수 있고, 이름 시작부터 일치하는 정규식도 사용할 수 있습니다. 예를 들어 `\[(.+?)\] (.+)`는 두 캡처 그룹을 함께 표시합니다. 잘못된 정규식은 건너뜁니다. 글꼴, 크기, 정렬, 대소문자, 밝은 테마와 어두운 테마의 글자색과 배경색을 지정할 수 있습니다. 구분선 규칙은 기본 레이블을 유지합니다.

**모양**에서 두 테마의 교차 행 배경색, 씬 강조 표시와 두께, 마우스를 올리거나 선택한 경우에만 세부 정보를 표시하는 간소화 모드를 설정할 수 있습니다. **일반 → 계층 구조**에서 공통 선 색상과 가로 연결선 표시 여부를 정하세요. 기본적으로 상위 계층 선만 파선입니다. **상위 계층 선을 파선으로 표시**를 끄면 모두 실선으로 바뀝니다.

</details>

<details>
<summary><strong>바로 편집 · 컴포넌트, 태그, 레이어, 단축키</strong></summary>

- **활성 상태**　왼쪽 체크박스나 점을 클릭하세요. ‘일반 → 활성 상태 → 마우스를 올릴 때만 표시’를 켜면 왼쪽 여백을 포함한 행 위에 포인터가 있을 때만 나타납니다. Shift 키를 누른 채 선택한 오브젝트를 클릭하면 화면 밖까지 포함해 선택된 모든 오브젝트에 새 상태가 적용됩니다. 선택 범위 밖을 Shift 키와 함께 클릭하면 해당 오브젝트만 바뀝니다. 기본적으로 드래그를 시작한 행과 상태가 같은 행만 바뀌며 다중 선택 시에는 선택 범위 안으로 제한됩니다. ‘일반’에서 깊이 모드 네 가지 중 하나를 선택하고 두 제한을 개별적으로 전환할 수 있습니다. 프리팹 모드에서는 활성 상태 컨트롤이 숨겨집니다.
- **태그와 레이어**　‘일반’에서 각각 켤 수 있습니다. 가로 또는 세로 순서를 정하고 Untagged를 숨기거나 기본색, 단색, 이름별 색상을 선택할 수 있습니다. 레이블을 클릭하면 다중 선택 시 선택 전체가, 그 외에는 클릭한 오브젝트만 바뀝니다. 레이어는 기본적으로 바로 아래 자식에도 적용됩니다. 대상만 변경하거나 모든 하위 오브젝트를 포함할 수도 있습니다.
- **컴포넌트 조작**　활성화 체크박스가 있는 컴포넌트는 아이콘 클릭으로 켜고 끕니다. Alt 키를 누른 채 클릭하면 선택을 유지하면서 플로팅 인스펙터에서 편집할 수 있습니다. 묶인 아이콘은 메뉴에서 대상을 선택하세요. 핀을 누르거나 제목 표시줄을 드래그해 창을 고정합니다. 기본적으로 계층 창에서 컴포넌트당 최대 세 개의 창을 열 수 있습니다. ‘컴포넌트 아이콘’에서 ‘아이콘 팩 활성화’를 끄면 계층 창, 컴포넌트 필터, 플로팅 창에서 Unity 기본 아이콘을 사용합니다. 아이콘 팩은 기본적으로 켜져 있으며 InspectorDecorator와 독립적으로 동작합니다. ‘컴포넌트당 최대 창 수’를 변경하거나 ‘같은 컴포넌트에 여러 창 허용’을 꺼서 창 하나를 재사용하세요. 개별 아이콘을 우클릭하면 Unity 메뉴가 열리고 Shift 키를 누른 채 우클릭하면 해당 유형이 숨겨집니다.
- **표시**　‘컴포넌트’에서 ‘Transform 숨기기’는 기본으로 켜져 있습니다. 끄면 Transform과 RectTransform이 표시됩니다. 다른 컴포넌트는 기본적으로 개별 표시됩니다. ‘같은 유형의 컴포넌트 묶기’를 켜면 같은 GameObject의 동일 유형이 묶입니다. 그림이 같아도 유형이 다르면 아이콘이 분리됩니다. 묶음은 처음으로 전환 가능한 컴포넌트를 기준으로 조작 가능한 모든 항목을 함께 전환합니다. 아이콘 개수 제한은 묶은 뒤 적용되며 0은 무제한입니다. **+N**에 마우스를 올리면 이름이 보이고 클릭하면 세부 정보를 확인할 수 있습니다. 누락된 스크립트는 별도로 경고합니다.
- **컴포넌트 필터**　‘컴포넌트’ 왼쪽에서 Unity 컴포넌트와 스크립트의 기본값을 따로 지정합니다. 카테고리를 선택하거나 그룹을 추가하고 프로젝트 창에서 스크립트를 드래그하세요. 검색은 현재 목록을 좁힙니다. ‘모두 초기화’, ‘모두 표시’, ‘모두 제외’는 일치하는 유형에만 적용됩니다.
- **유형별 규칙**　체크하면 표시하고 해제하면 제외합니다. 카테고리 기본값이 바뀌어도 유지됩니다. 유형을 우클릭하고 ‘기본값’을 선택하면 카테고리 설정을 다시 따릅니다. ‘제외됨’에서 직접 제외한 유형을 볼 수 있습니다.
- **마우스 오버 단축키**는 기본적으로 꺼져 있습니다. ‘일반’에서 켠 다음 계층 창에 포커스를 두고 오브젝트에 마우스를 올리세요.

| 키 | 동작 |
| --- | --- |
| A | 활성 상태 전환 |
| F | 씬 뷰에서 오브젝트에 초점 맞추기 |
| D / Shift+D | 기본 부모 설정 또는 해제 |
| E / Shift+E | 가지 펼치기와 접기 전환 또는 해당 가지만 펼치기 |
| Ctrl/Cmd+Shift+E | 모든 가지 접기 |
| X | 확인 후 삭제 (별도 활성화 필요) |

</details>

<details>
<summary><strong>선택적 컴포넌트 아이콘 팩 · 설정과 제공자 API</strong></summary>

기본적으로 Unity 컴포넌트 아이콘을 사용합니다. 지원되는 아이콘 팩을 설치하면 계층 창과 컴포넌트 브라우저 양쪽에 적용됩니다. Unity가 에디터 어셈블리를 로드할 때 HierarchyDecorator가 팩을 자동으로 찾습니다.

팩을 만들려면 다음 어셈블리 특성을 에디터 코드에 추가하고 `Example.Icons`를 같은 어셈블리에 있는 제공자 클래스의 전체 이름으로 바꾸세요.

```csharp
[assembly: System.Reflection.AssemblyMetadata("UnityDecorator.ComponentIconProvider", "Example.Icons")]
```

해당 클래스에 `public static UnityEngine.Texture2D Get(System.Type type)`를 구현합니다. 지원하는 유형에는 아이콘을, 나머지에는 `null`을 반환하세요. HierarchyDecorator는 어셈블리 전체 이름을 서수 순으로 검사해 처음 발견한 null이 아닌 아이콘을 사용합니다. 제공자가 아이콘을 반환하지 않으면 Unity 아이콘을 유지합니다. 팩에서 HierarchyDecorator를 참조할 필요는 없습니다.

</details>

<details>
<summary><strong>환경 설정과 데이터 · 언어, 초기화, 공유 팔레트, 저장 위치</strong></summary>

표시 옵션과 컴포넌트 필터는 `UserSettings/UnityDecorator/HierarchyDecorator.Settings.asset`에 저장됩니다. 파일이 없으면 기본값으로 시작합니다. Preferences에서 설정을 변경할 수 있습니다.

자동 감지, 영어, 일본어, 한국어, 중국어 번체, 중국어 간체 중 선택할 수 있습니다. GitHub 옆 복원 버튼을 누르고 확인하면 표시, 입력, 스타일, 필터가 초기화됩니다. 개인 행 색상, 북마크, 팔레트 항목은 유지됩니다.

HierarchyDecorator, ProjectDecorator, AnimationDecorator는 `UserSettings/UnityDecorator/UnityDecorator.Palette.json` 에서 사용자 지정 색상 견본과 마지막으로 선택한 색상을 공유합니다. HierarchyDecorator와 ProjectDecorator는 사용자 지정 텍스처 GUID도 공유합니다. 각 패키지는 독립적으로 사용할 수 있습니다. 사용자 지정 견본이나 아이콘을 우클릭하면 팔레트에서 삭제됩니다. 이미 적용된 색상과 아이콘은 유지됩니다. 팔레트 변경 사항과 마지막으로 선택한 색상은 즉시 저장되며 Unity 실행 취소 기록에 포함되지 않습니다. 실행 취소와 다시 실행은 오브젝트에 지정한 색상 또는 아이콘에 적용됩니다.

> **여러 버전을 함께 사용하는 경우**
>
> HierarchyDecorator 2.2.0, ProjectDecorator 1.2.0, AnimationDecorator 1.0.0은 팔레트 전체를 실행 취소 기록에 저장합니다. 이전 작업을 취소하면 업데이트 후 추가한 견본이나 아이콘도 삭제될 수 있습니다. 편집 전에 팔레트를 공유하는 모든 도구를 업데이트하세요.

행 색상, 오브젝트 북마크, 씬 북마크는 `UserSettings/UnityDecorator/HierarchyDecorator.Data.asset`에 저장됩니다. 환경 설정을 복원해도 이 파일은 바뀌지 않습니다. 씬 북마크는 씬 GUID를 사용하므로 프로젝트를 옮길 때 UnityDecorator 폴더와 씬 메타데이터를 유지하세요. **Unity 오브젝트 아이콘, 활성 상태, 컴포넌트, 태그 또는 레이어를 변경하면 오브젝트 자체가 수정됩니다.** Unity 실행 취소로 되돌릴 수 있습니다. 런타임 어셈블리는 추가되지 않습니다.

에디터 확장에서 환경 설정 탭을 추가하려면 매개변수 없는 공개 생성자가 있는 구체 클래스에서 `VRCLearn.HierarchyDecorator.Editor.IHierarchySettingsPage`를 구현하세요. 제목, 정렬 순서, IMGUI 그리기 메서드를 제공합니다. 확장 페이지는 기본 탭 세 개 뒤에 표시됩니다.

</details>

## UnityDecorator 도구 모음

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## 라이선스

[MIT](../LICENSE-MIT.md) 또는 [Apache-2.0](../LICENSE-APACHE.md) 중 선택하세요(`MIT OR Apache-2.0`). 허용 범위는 [NOTICE.md](../NOTICE.md)를 참조하세요.
