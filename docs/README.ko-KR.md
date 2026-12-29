<p align="center">
  <a href="https://github.com/VRCLearn/UnityDecorator"><img src="assets/icon.svg" width="84" alt="UnityDecorator"></a>
</p>

<p align="center">
  <a href="../README.md">English</a>&nbsp;·&nbsp;<a href="README.ja-JP.md">日本語</a>&nbsp;·&nbsp;<strong>한국어</strong>&nbsp;·&nbsp;<a href="README.zh-CN.md">简体中文</a>&nbsp;·&nbsp;<a href="README.zh-TW.md">繁體中文</a>
</p>

<h1 align="center"><img src="assets/banners/ko-KR.svg" width="100%" alt="Unity 계층 창에 북마크, 계층별 색상, 컴포넌트 아이콘을 추가하는 HierarchyDecorator"></h1>

<p align="center">
  <a href="https://vrclearn.github.io/HierarchyDecorator/"><img src="assets/buttons/ko-KR/vpm.svg" alt="VPM으로 설치"></a>
  <a href="https://github.com/VRCLearn/HierarchyDecorator/releases/latest"><img src="assets/buttons/ko-KR/download.svg" alt=".unitypackage 다운로드"></a>
  <a href="#install-via-git"><img src="assets/buttons/ko-KR/upm.svg" alt="Git으로 설치"></a>
</p>

<p align="center">
  <a href="https://github.com/VRCLearn/HierarchyDecorator/releases/latest"><img src="https://img.shields.io/github/v/release/VRCLearn/HierarchyDecorator?label=version&amp;color=156b54" alt="Version"></a> &nbsp; · &nbsp; Unity 2022.3+ &nbsp; · &nbsp; 에디터 전용 &nbsp; · &nbsp; <a href="guide.ko-KR.md#installation">설치</a> &nbsp; · &nbsp; <a href="guide.ko-KR.md">시작하기</a>
</p>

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

<a id="install-via-git"></a>

## Git으로 설치

Git 또는 UnityPackage로 설치하면 Unity 기본 아이콘을 사용할 수 있습니다. 아이콘 팩을 사용하려면 [EditorIcons](https://github.com/VRCLearn/EditorIcons)와 VRCIcons 같은 팩을 설치하세요.

Unity에서 **Window → Package Manager → + → Add package from git URL** 을 선택하고 아래 URL을 붙여넣은 후 **Add** 를 누릅니다.

```text
https://github.com/VRCLearn/HierarchyDecorator.git?path=/Packages/com.vrclearn.hierarchydecorator
```

## 에디터 도구 개발자용

[Hierarchy 버튼 연동 가이드(영문)](hierarchy-providers.md)에서 패키지 종속성이나 어셈블리 참조를 추가하지 않고 HierarchyDecorator에 컨트롤 배치를 맡기는 방법을 확인하세요.

## UnityDecorator 도구 모음

[**UnityDecorator**](https://github.com/VRCLearn/UnityDecorator) · [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) · [InspectorDecorator](https://github.com/VRCLearn/InspectorDecorator) · [AnimationDecorator](https://github.com/VRCLearn/AnimationDecorator) · [VRCIcons](https://github.com/VRCLearn/VRCIcons)

## 라이선스

[MIT](../LICENSE-MIT.md) 또는 [Apache-2.0](../LICENSE-APACHE.md) 중 선택하세요(`MIT OR Apache-2.0`). 허용 범위는 [NOTICE.md](../NOTICE.md)를 참조하세요.
