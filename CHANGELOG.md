# Changelog

QuroGrid 공개 API 변경 기록. 형식: 버전 — 날짜, 그 아래 Added / Changed / Fixed / `BREAKING:`.
소비자(QuroERP)는 버전을 올리기 전에 이 파일을 읽는다.

## Unreleased

## 0.6.0-alpha.1 — 2026-12-15
QuroERP 1.1 요청 G1·G3~G10 (A-82~A-90). 기본값으로는 기존 화면이 그대로지만, `Validate()` 결과와 비어 있는 필수 셀 배경이 바뀌어 MINOR를 올린다. 소비자 조치: 아래 Changed 두 항목 확인, 새 기능을 켜는 화면은 리소스 키 추가
- Changed: `QuroDataSet.Validate()`가 열 메타 `MaxLength`·`Scale`도 검사한다 (A-86, A-63 변경, GS-118). 소비자 조치: `[MaxLength]`·`Scale`이 있는 열에서 그 값을 넘는 행이 이제 오류로 나온다. 로컬라이저에 `quro.validation.maxLength`·`quro.validation.scale` 추가
- Changed: 편집 가능한 필수 셀이 비어 있으면 연노랑 배경(`quro-required`, 토큰 `--quro-required-bg`) (A-82, GS-114). 소비자 조치: 없음. 색을 바꾸려면 토큰을 지정
- Added: 최대 길이·소수 자릿수를 넘는 값에 셀 오류 표시(값은 유지), `QuroDataSet.AutoMarkErrors`(기본 false, 켜면 `Validate()`가 오류 셀을 표시), `ValidationKeys.MaxLength`·`Scale` (A-86, GS-118)
- Added: `QuroGrid.RowBadge`, `RowBadge`, `RowBadgeLevel`, `QuroDataSet.SetRowMark`·`GetRowMark` — 행 상태 열의 배지와 ⚠ 행 표시 (A-83, GS-115)
- Added: `QuroGrid.ShowCheckColumn`·`OnCheckedChanged`·`GetCheckedRowKeys()`·`ToggleRowCheck`·`ToggleAllChecks`, `CheckedChangedArgs`, `GridKeys.RowCheck`·`RowCheckAll` — 행 상태를 바꾸지 않는 체크 열 (A-84, GS-116). 소비자 조치: 켠다면 리소스 키 `quro.rowcheck.row`·`quro.rowcheck.all` 추가
- Added: `QuroColumn.ButtonEnabled` — 행마다 버튼 사용 여부 (A-85, GS-117)
- Added: `FieldDef.GridSpan`, TOON `form.cols` 6·12 허용 — 폼 12칸 (A-87, GS-D23). 소비자 조치: 폼 렌더러는 `GridSpan`으로 12칸 격자에 놓을 수 있다. `cols`가 1·2·3·4·6·12가 아닌 정의는 이제 V-03 (이전에는 검사하지 않았다)
- Added: `QuroGrid.NewRowPlaceholderKey`, `CommitNewRow` — 값을 입력하면 행이 추가되는 입력 행 (A-88, GS-119)
- Added: Shift+Enter(반대 방향 이동), Ctrl+D(위 행 값 복사, `FillDown`) (A-89, GS-120)
- Added: `QuroGrid.ShowEditMark`(✎ 편집 표시, 토큰 `--quro-edit-mark`)·`ColumnLines`(세로 구분선), 합계 행이 스크롤해도 아래에 고정 (A-90, GS-121)
- Changed: 패키지 의존성 `Microsoft.AspNetCore.Components.Web`·`Microsoft.Extensions.Localization.Abstractions` 10.0.11 → 10.0.16 (보안 권고 GHSA-rqwp-67g9-2w53 경고로 빌드가 실패해서). 소비자 조치: 소비자도 ASP.NET Core 10.0.16 이상

## 0.5.0-alpha.11 — 2026-12-04
- Added: `CellType.Link`, `QuroColumn.Href`, CSS 클래스 `quro-link`, 색 토큰 `--quro-link` — `{필드}` 템플릿으로 채운 주소로 가는 읽기 전용 링크 셀. 클릭·Enter로 이동(서버 호출 없음), 미저장 변경이 있으면 이탈 확인(A-20)을 거침 (A-81, GS-113, QuroERP 요청). 소비자 조치: 없음. 임시 "송장 열기" 버튼은 Link 열로 바꿀 수 있다

## 0.5.0-alpha.10 — 2026-11-07
- Fixed: 모든 셀이 빈칸인 합계 행이 약 5px로 줄어들던 문제. 값이 있을 때와 같은 높이를 유지한다 (A-80, GS-112). 소비자 조치: 없음
- Added: 글자가 잘린 셀에 마우스를 올리면 전체 글자를 브라우저 툴팁으로 표시 (A-79, GS-111). 소비자 조치: 없음
- Added: `QuroColumn.MergeRepeated`, CSS 클래스 `quro-merge-repeat`·`quro-merge-continues` — 같은 값이 이어지는 셀을 합쳐 보이기 (표시만, A-78, GS-110). 소비자 조치: 없음
- Added: `QuroColumn.VAlign`, `ColumnVAlign`, CSS 클래스 `quro-valign-middle`·`quro-valign-bottom` — 셀 세로 정렬 (A-77, GS-109). 기본은 지금처럼 위쪽. 소비자 조치: 없음
- Added: `Aggregate.Count`·`Avg`·`Min`·`Max` (합계 행·그룹 소계), `QuroDataSet<T>.Sum`·`Count`·`Average`·`Min`·`Max` (A-76, GS-108). 서버 페이징 그리드에서 새 집계는 빈칸. 소비자 조치: 기존 화면은 없음. 새 집계를 쓰는 화면은 내보내기 서버 코드가 `ExportColumn.Aggregate`의 새 값을 처리해야 한다
- Added: `QuroDataSet<T>.LoadAsync(http, url)`·`Clear()`, `LoadResult`·`LoadStatus` — REST(JSON) 조회와 비우기 (A-75, GS-107). 소비자 조치: 없음
- Fixed: 삭제 표시 행의 고정 셀이 반투명해 스크롤된 셀이 비치던 문제. 고정 셀은 글자 색으로 흐려진다 (GS-106). 소비자 조치: 없음
- Added: 행 상태 열 `ShowRowState` — 신규·수정·삭제 행에 기호 표시, `GridKeys.RowStateInserted`·`RowStateUpdated`·`RowStateDeleted`, 색 토큰 `--quro-row-state-*` (A-74, GS-106). 소비자 조치: 켜는 화면은 로컬라이저에 `quro.rowstate.*` 키를 추가
- Added: 트리 그리드 편집 — `AddChildRow`, Insert 형제·Ctrl+Insert 자식, 부모 삭제 시 하위까지 Undo 한 단계로 삭제, 붙여넣기는 새 행을 만들지 않음 (A-61, GS-105). 소비자 조치: 없음 (트리 파라미터를 쓰지 않으면 동작 변화 없음)
- Added: 트리 그리드 표시 — `TreeKeyField`·`TreeParentField`·`TreeColumn`, `ExpandTreeRow`·`ExpandAllTree`·`CollapseAllTree`, `role="treegrid"`, Ctrl+←→ (A-61, GS-104). 소비자 조치: 없음 (트리 파라미터를 주지 않으면 동작 변화 없음)
- Added: `QuroDataSet<T>.QueryRowKeys(filter, sort, includeDeleted)` — 조건으로 행 키 목록을 돌려주는 조회 함수. 순서·상태를 바꾸지 않는다 (A-54, GS-103). 소비자 조치: 없음

## 0.5.0-alpha.9 — 2026-11-07
- Added: `QuroGrid.Width`와 `QuroGrid.ScrollButtons` (기본 false) — 스크롤할 곳이 남은 방향에 ▲▼◀▶ 버튼. 한 번에 한 행·한 열, 누르면 반복, 서버 호출 없음 (A-73, GS-101). 소비자 조치: 켠다면 리소스 키 `quro.scroll.up`·`down`·`left`·`right` 추가
- Changed: 그리드 루트가 `.quro-grid-frame` 안에 있고(버튼이 없으면 상자 없음), `.quro-grid`가 `box-sizing: border-box`라 `Height`가 테두리를 포함한다(2px 차이) (GS-101). 소비자 조치: 없음, 단 `.quro-grid`의 직계 부모를 가정한 CSS는 확인
- Changed: 셀 기본 정렬. 숫자(`Number`·`Currency`·숫자 필드의 `Text`·`Label`)는 오른쪽, `Check`·`Combo`·`Button`·`Image`는 가운데, 나머지는 왼쪽. 합계·소계·에디터가 따르고 헤더는 왼쪽 그대로 (A-72, GS-102). 소비자 조치: 없음, 단 기존 화면의 모양이 바뀐다. 예전 정렬이 필요한 열은 `Align`으로 지정
- Added: `QuroColumn.Align` (`ColumnAlign?`) — 열별 정렬. TOON `align`도 이제 적용된다 (A-72, GS-102)
- Added: `QuroGrid.ShowRowNumbers`·`RowNumberHeaderKey` — 표시 전용 행 번호 열. 화면 순서 1..N, 추가·삭제·정렬·필터·그룹·Undo 뒤 갱신, 행 상태 변경 없음, 포커스·복사·내보내기 제외 (A-71, GS-100). 소비자 조치: 없음
- Fixed: 그리드가 열 전체보다 좁을 때 멀리 스크롤하면 고정 열이 함께 밀려 나가던 문제. `.quro-row`가 이제 셀 전체 폭이다 (GS-100). 소비자 조치: 없음

## 0.5.0-alpha.8 — 2026-11-07
- Added: `QuroGrid.RowReadOnly` (`Func<object, bool>`) — 앱 함수로 행 전체를 잠근다. 셀 `aria-readonly`, 회색(`quro-row-readonly`, 토큰 `--quro-readonly-bg`), 편집·붙여넣기 거부. 포커스·복사·Button/Image 클릭·행 삭제는 그대로 (A-70, GS-099). 소비자 조치: 없음
- Added: `QuroGrid.EditOnSelect` (기본 false) — 편집 가능한 셀에 서면 브라우저 에디터가 바로 열린다(서버 호출 없음, R2). 글자 전체 선택·입력하면 덮어씀·화살표는 셀 이탈·F2는 커서 모드·Esc는 되돌림, 셀을 떠날 때 글자가 바뀐 경우에만 `CommitEdit` 1회 (A-58, GS-098). 소비자 조치: 없음

## 0.5.0-alpha.7 — 2026-11-01
그리드 Mask·Image·Label 셀 (A-56). BREAKING 없음. 소비자 조치: 없음 (쓰려면 `QuroGridVersion`을 0.5.0-alpha.7로)
- Added: `CellType.Label` — 정적 텍스트. `ReadOnly` Text처럼 포커스·복사·필터·정렬 가능, 편집·붙여넣기 없음. 글자색은 토큰 `--quro-label`(CSS `[data-type="label"]`, `CellStyle` 톤이 이김) (A-56, GS-097). 소비자 조치: 없음
- Added: `CellType.Image` — 문자열 열의 URL을 행 높이에 맞춰 비율 유지로 표시(`quro-image`), 대체 텍스트는 선택 `TextField`, 편집·붙여넣기 없음, Ctrl+C는 URL (A-56, GS-096). 소비자 조치: 없음
- Added: `QuroGrid.OnCellClick`(`CellClickArgs<TItem>`: `RowKey`·`Field`·`Item`·`Value`) — Image 셀의 클릭·Enter·Space, 삭제 표시 행 제외. 다른 셀 타입은 내지 않는다 (A-56 결정 1(a)). JS 진입점 `ClickCell`. 소비자 조치: 없음
- Added: `CellType.Mask`와 `QuroColumn.Mask` — 문자열 열에 마스크 입력(`0`·`A`·`*`·`\`, QuroMaskBox와 같은 문법), 고정 문자를 뺀 입력 문자만 저장, 셀·에디터·필터·그룹 머리는 고정 문자와 함께 표시, 덜 채우거나 맞지 않으면 확정하지 않음(편집 유지)·붙여넣기 `Invalid`, 입력 중 고정 문자 넣기는 quro-grid.js (A-56, GS-095). 소비자 조치: 없음
- Added: `ExportColumn.Mask` (끝에 붙인 선택 인자, 기본 null) — 저장 API가 내보내기 파일에 고정 문자를 넣을 수 있게. 소비자 조치: 없음 (위치 인자로 `ExportColumn`을 만드는 코드는 그대로 컴파일됨)
- Changed: `QuroMask`가 `Quro.UI`(internal)에서 `Quro.Grid.Data`(public)로 옮겨졌다 — 그리드와 QuroMaskBox가 같은 규칙을 쓴다. `QuroMaskBox`·`QuroStaticText.Mask` 동작은 그대로. 소비자 조치: 없음

## 0.5.0-alpha.6 — 2026-11-01
그리드 Combo 코드 DataSet 바인딩·연동 콤보 (A-57). BREAKING 없음. 소비자 조치: 없음 (쓰려면 `QuroGridVersion`을 0.5.0-alpha.6으로)
- Added: 그리드 Combo 셀의 코드 DataSet 바인딩 (A-57, GS-094) — `QuroColumn.OptionsSource`(`IQuroDataSet`)·`ValueField`·`TextField`, 연동 콤보 `FilterField`·`ParentField`(부모 값이 바뀌어 자식 코드가 목록에서 빠지면 자식 셀을 비움). 코드 DataSet이 바뀌면 그리드가 스스로 다시 그림. `Options`와 함께 쓰면 `ArgumentException`. 소비자 조치: 없음 (`Options`·`OptionsFor` 그대로)
- Added: `Quro.Grid.Data`의 `IQuroDataSet` — `QuroDataSet<T>`가 구현하는 제네릭 아닌 읽기 전용 인터페이스(`RowKeys`·`GetValue`·`GetState`·`GetColumn`, 이벤트 `ValueChanged`·`RowAdded`·`RowDeleted`·`Loaded`). 소비자 조치: 없음

## 0.5.0-alpha.5 — 2026-11-01
nuget.org 게시용 재릴리스. 패키지 코드는 0.5.0-alpha.4와 같다. BREAKING 없음. 소비자 조치: 없음
- Fixed (테스트·문서): 날짜 표시 테스트가 개발 PC의 Windows 날짜 설정(ko-KR `yyyy-MM-dd`)에 기대던 것을 표준 culture 데이터(`useUserOverride: false`)로 고침. consumer-contract 4.6의 ko 표시 예를 표준 형식 `2026. 10. 30.`으로 바로잡고, `yyyy-MM-dd`를 원하면 앱이 `ShortDatePattern`을 지정한 culture를 넘긴다고 적음

## 0.5.0-alpha.4 — 2026-11-01
첫 nuget.org 게시. 코드는 0.5.0-alpha.3과 같다. BREAKING 없음. 소비자 조치: 없음 (nuget.org에서 받으려면 `QuroGridVersion`을 0.5.0-alpha.4로)
- Changed: 패키지 메타데이터 — 다섯 패키지 모두 설명·프로젝트 URL·저장소 URL·패키지 README(`docs/nuget/README.md`)를 갖는다

## 0.5.0-alpha.3 — 2026-10-31
그리드 계산 열·조건부 스타일 (A-59). BREAKING 없음. 소비자 조치: 없음 (쓰려면 `QuroGridVersion`을 0.5.0-alpha.3으로)
- Added: `QuroColumn.Compute`(행 → 표시 전용 값, 읽기 전용·저장 안 함·합계 Sum 가능·필터·정렬·그룹·내보내기 제외)와 `QuroColumn.CellStyle`(행·값 → `CellTone`), 새 열거형 `CellTone`, CSS 클래스 `quro-tone-*`, 토큰 `--quro-tone-danger`·`-success`·`-muted`·`-highlight` (A-59, GS-092·GS-093). 소비자 조치: 없음

## 0.5.0-alpha.2 — 2026-10-31
QuroUI 마스크 박스 (A-69), 셀 선택 목록 키보드 (A-68). BREAKING 없음. 소비자 조치: 없음 (쓰려면 `QuroGridVersion`을 0.5.0-alpha.2로)
- Added: `Quro.UI` `QuroMaskBox<TItem>` — 마스크 입력(`0` 숫자·`A` 글자·`*` 글자나 숫자·`\` 고정), 고정 문자를 뺀 입력 문자만 저장, 덜 채우면 마지막 값으로, 브라우저에서 고정 문자 넣기·맞지 않는 문자 버리기 (Control Spec 11, A-69, GS-U17~GS-U19). `QuroStaticText.Mask` (GS-U20). 소비자 조치: 없음
- Added: 열린 셀 달력·Combo 목록의 키보드 — 화살표로 강조 이동(달력 ←→ 하루·↑↓ 한 주, 목록 ↑↓), Enter로 고르기. 강조 이동은 서버 호출 없음 (A-68, GS-091). 소비자 조치: 없음

## 0.5.0-alpha.1 — 2026-10-31
MudBlazor 제거 (A-67). **BREAKING (의존성)**. 소비자 조치: MudBlazor를 쓰면 앱에 `MudBlazor` 패키지 참조 추가, 다크 모드는 `--quro-*` 토큰으로
- BREAKING (의존성): `Quro.Grid` 패키지가 MudBlazor를 참조하지 않는다 (A-67, GS-090). 소비자 조치: 앱이 MudBlazor 컴포넌트(다이얼로그 등)를 쓰면 `<PackageReference Include="MudBlazor" …>`를 직접 추가. 쓰지 않으면 `AddMudServices()`·MudBlazor CSS·JS 등록을 지워도 된다
- Changed: 셀 달력(Date)·목록(Combo)을 그리드가 직접 그린다 (A-67, GS-060·GS-061). 달력은 브라우저에서 그리고 달 넘김은 서버 호출 없음, 날짜·항목을 고를 때만 1회. 키·동작(Alt+↓, 고르면 확정, Esc 취소)은 그대로. 소비자 조치: 없음 (`.mud-*` 클래스로 목록을 고친 CSS가 있으면 `.quro-calendar`·`.quro-cal-*`·`.quro-options`·`.quro-option`으로)
- Added: `QuroGrid.PickDate(string? iso)`, `QuroGrid.PickOption(int index)` — quro-grid.js가 부르는 선택 목록 확정 (JS 진입점, A-67). 소비자 조치: 없음
- BREAKING (표시): `quro-grid.css`·`quro-ui.css`가 `--mud-palette-*` 대체값을 쓰지 않는다 (A-38 개정). MudBlazor 테마(다크 모드 포함)를 자동으로 따르지 않는다. 소비자 조치: 테마 색이 필요하면 `--quro-*` 토큰을 `body` 등에 둔다 (consumer-contract 1장)

## 0.4.0-alpha.4 — 2026-10-30
QuroUI 라벨·정적 텍스트 (A-66). BREAKING 없음. 소비자 조치: 없음 (쓰려면 `QuroGridVersion`을 0.4.0-alpha.4로)
- Added: `Quro.UI` `QuroLabel`(다국어 라벨), `QuroStaticText<TItem>`(DataSet 열 값 읽기 전용 표시, `Format`·`Culture`, 기본 형식은 열 형식·`Scale`에서) (Control Spec 11, A-66, GS-U14~GS-U16). 소비자 조치: 없음

## 0.4.0-alpha.3 — 2026-10-30
QuroUI 날짜 선택기 (A-65). BREAKING 없음. 소비자 조치: 없음 (쓰려면 `QuroGridVersion`을 0.4.0-alpha.3으로)
- Added: `Quro.UI` `QuroDatePicker<TItem>` — 날짜·기간(`ToField`)·월 모드(`Month`, `yyyy-MM`) 선택기: culture 짧은 날짜 표시·입력(숫자만 입력 포함), 브라우저 달력, 끝이 시작보다 앞이면 거부 (Control Spec 10, A-65, GS-U10~GS-U13). 소비자 조치: 없음

## 0.4.0-alpha.2 — 2026-10-30
QuroUI 콤보 박스 (A-64). BREAKING 없음. 소비자 조치: 없음 (쓰려면 `QuroGridVersion`을 0.4.0-alpha.2로)
- Added: `Quro.UI` `QuroComboBox<TItem, TCode>`, `QuroListColumn` — 코드 DataSet 목록 콤보 박스: 브라우저 거르기, 빈 항목, 코드 표시, 여러 열 목록, 연동 콤보, 체크 다중 선택(`Separator` 기본 `|`) (Control Spec 9, A-57·A-64, GS-U05~GS-U09). 소비자 조치: 없음 (`quro-ui.css` 링크는 0.4.0-alpha.1과 같다)

## 0.4.0-alpha.1 — 2026-10-30
DataSet 열 메타 (A-52), 새 패키지 `Quro.UI`의 `QuroTextBox` (A-53·A-63), 그리드 활성 행 ↔ DataSet 현재 행 (A-62). **BREAKING (동작)**: `Validate`가 열 `Required`도 검사. 소비자 조치: DTO의 `[Required]`·`[DefaultValue]`가 화면 의도와 맞는지 확인, `Quro.UI`를 쓰려면 패키지 참조와 `quro-ui.css` 링크 추가
- Added: 새 패키지 `Quro.UI` — `QuroTextBox<TItem>`, `QuroCharType`, `quro-ui.js`·`quro-ui.css` (A-53·A-63, GS-U01~GS-U04). 소비자 조치: 쓰려면 `Quro.UI` 참조와 `<link href="_content/Quro.UI/quro-ui.css">` 추가
- BREAKING (동작): `Validate`가 열 메타 `Required`도 검사한다 (A-63, GS-089). `T`의 `[Required]`, `SetColumn`, 정의 `req`로 필수가 된 필드가 비어 있는 추가·수정 행은 `quro.validation.required` 오류. `MaxLength`는 검사하지 않음. 소비자 조치: DTO의 `[Required]`가 화면 필수와 맞는지 확인 (저장 차단이 새로 생길 수 있음)
- Changed: `<QuroGrid Definition>`이 `req: true` 열의 DataSet 열 메타 `Required`를 채운다 (A-52, GS-D22). `Validate` 결과는 그대로(규칙은 이미 `SetRule`로 들어감). 소비자 조치: 없음
- Added: `QuroDataSet.Columns`·`GetColumn`·`SetColumn`, `DataSetColumn` — 열 메타를 `T`의 특성에서 만들고 화면 정의로 보완 (A-52, GS-086~GS-088). Changed: 템플릿 없는 `AddRow`·`AddBlankRow`가 `[DefaultValue]`(또는 `SetColumn`의 `Default`) 값을 채운다. 소비자 조치: DTO에 `[DefaultValue]`가 있으면 새 행 초기값이 그 값이 되는지 확인
- Added: 그리드 활성 행 ↔ `QuroDataSet.CurrentRowKey` 양방향 연동 (A-62, GS-085). 앱이 `MoveTo`하면 그리드 활성 셀이 그 행으로 옮겨진다 (포커스는 그대로). 소비자 조치: 없음
- Changed: 활성 행 알림을 `OnSelectionChanged` 구독과 관계없이 보낸다 (행이 멈춘 뒤 100ms에 1회, A-62). 같은 행 안의 이동·입력은 그대로 서버 호출 없음. 소비자 조치: 없음

## 0.3.0-alpha.2 — 2026-10-30
DataSet 현재 행·변경 알림 (A-51), 소비자 계약 2·3장 확정 (A-49, 문서만). BREAKING 없음. 소비자 조치: 코드 변경 없음 (A-49 항목의 파라미터 모양·lookup 파일 이름 확인)
- Added: `QuroDataSet.CurrentRowKey`·`MoveTo`, 이벤트 `CurrentRowChanged`·`ValueChanged`·`RowAdded`·`RowDeleted`·`Loaded`·`Saved`, 인수 `CurrentRowChangedEventArgs`·`DataSetValueChangedEventArgs`·`DataSetRowEventArgs`·`DataSetSavedEventArgs` — 여러 컨트롤이 한 DataSet의 현재 행을 함께 쓰고 변경을 받는다 (A-51, GS-082~GS-084). 기존 동작은 그대로. 소비자 조치: 없음
- Changed (문서만): 소비자 계약 2·3장 확정 (A-49). `AddQuroGrid`·`IQuroCodeListSource`·`IQuroQueryResolver`는 만들지 않는다 — 앱은 `OptionsFor`·`LookupFor`·`ItemsProvider`·`Localizer` 파라미터로 넘긴다. 코드도움 정의 파일 이름은 `{id}.lookup.toon` 필수. 코드 변경 없음. 소비자 조치: 공통코드·코드도움 서비스를 파라미터 모양에 맞추고, lookup 파일을 `<id>.lookup.toon`으로

## 0.3.0-alpha.1 — 2026-10-29
코드도움 정의 `*.lookup.toon` v0.3 (T-08, A-48, 묶음 L-1~L-3). BREAKING 없음. 소비자 조치: 없음 (쓰려면 `{id}.lookup.toon` 파일과 카탈로그 키를 추가)
- Changed: `quro-deflint`가 `*.lookup.toon`도 검사한다 (V-01~V-03·V-33, 카탈로그가 있으면 V-34와 화면 교차 검사 V-35~V-37, A-48). 표준 오류 요약이 `N screen(s), M lookup(s), K error(s)`로 바뀜. 소비자 조치: 없음
- Added: `ScreenDefValidator.Validate(LookupDef)` (V-34), 생성자 `ScreenDefValidator(catalog, lookups)` — 화면 × lookup 교차 검사 V-35~V-37 (GS-D20·GS-D21, A-48). 기존 생성자 동작은 그대로. 소비자 조치: 없음
- Added: `LookupDefLoader.Load`, `LookupDef`·`LookupParamDef`·`LookupQueryDef`·`LookupColumnDef`, `LookupParamType` — 코드도움 정의 `*.lookup.toon` (T-08, GS-D18·GS-D19, A-48). 구조 오류 V-33. 소비자 조치: 없음

## 0.2.0-alpha.2 — 2026-10-29
CSV 올리기 `ImportRows` (G-05). BREAKING 없음. 소비자 조치: 없음
- Added: `QuroGrid.ImportRows(fields, rows)`, `ImportResult` — CSV 올리기 (G-05, GS-D17, A-47). 앱이 파싱한 행을 붙여넣기 경로로 끝에 추가. 소비자 조치: 없음

## 0.2.0-alpha.1 — 2026-10-29
화면 정의(TOON) 묶음 D-1~D-6. 새 패키지 `Quro.Grid.Definition`·`Quro.Grid.DefLint`, `Quro.Grid`가 `Quro.Grid.Definition`을 참조. BREAKING 없음. 소비자 조치: 새 리소스 키 3개(`quro.validation.minExclusive`·`maxExclusive`·`notEqual`) 문구 추가
- Added: `Quro.Grid.DefLint` 패키지 — .NET 도구 `quro-deflint <폴더> [--catalog catalog.json]` (T-12, GS-D16, A-46). CI에서 화면 정의를 검사한다. 출력 `파일:줄: V-xx 메시지`, 종료 코드 0/1/2
- Added: `QuroGrid.LookupFor`·`OptionsFor` — 정의 열(`lookup`·`select`)의 코드 조회 함수·목록을 앱이 준다 (A-46)
- Added: `QuroDataSet.AddBlankRow` — 손대지 않은 동안 `Validate`·`GetChanges`·`HasChanges`가 건너뛰는 입력용 빈 행. `initRows`가 이것을 쓴다 (A-46)
- Added: `<QuroGrid Definition="@gridDef">` (T-11, GS-D11~GS-D15, A-45) — 정의에서 열·고정 열·삭제 행 표시·클립보드·합계 행·페이지 크기·검증 규칙·`initRows`. `Quro.Grid`가 `Quro.Grid.Definition`을 참조
- Added: `QuroGrid.Clipboard` (G-03), `QuroColumn.NewRowOnly` (G-01), `QuroColumn.Filterable`·`Sortable`·`Groupable` (G-04)
- Added: `FieldRule.MinExclusive`·`MaxExclusive`·`NotEqual`·`MessageKey`, `ValidationKeys.MinExclusive`·`MaxExclusive`·`NotEqual` (G-02). 소비자 조치: 새 리소스 키 3개 `quro.validation.minExclusive`·`maxExclusive`·`notEqual`의 문구를 `IStringLocalizer`에 추가
- Changed: `QuroDataSet` 필드 이름을 정확히 같은 이름이 없으면 대소문자 무시로도 찾는다 (정의 id camelCase ↔ DTO PascalCase). 기존 이름은 그대로 동작
- Added: `Quro.Grid.Definition` 패키지 (GS-D01·GS-D02, A-44) — `ScreenDefLoader.Load`, `DefinitionResult<T>`, `DefinitionError`, `SourceInfo`, 모델 `ScreenDef`·`PermDef`·`FormDef`·`FieldDef`·`ReadOnlyRule`·`GridDef`·`ColumnDef`·`RuleDef`·`ValidateDef`, 열거형 `ScreenLayout`·`ToolbarCommand`·`FieldType`·`FieldMode`·`CaseRule`·`ColumnType`·`ColumnEdit`·`ColumnAlign`·`RuleAction`·`DeletedRowsMode`. strict TOON 서브셋(설계서 3장), 오류 V-01~V-03. 소비자 조치: 없음 (새 패키지)
- Added: `RuleExpression.Parse`·`Evaluate(valueOf, columnValues)`, `LockExpression.Parse`·`Evaluate` (GS-D08~GS-D10) — 화이트리스트 식, `decimal`, 빈 값 0, 0으로 나누기 = null. `ScreenDefLoader.Load`가 식·lockWhen 문법과 lockWhen 필드를 V-18로 보고. 소비자 조치: 없음
- Added: `ScreenDefValidator.Validate`, `IQuroDefinitionCatalog` (GS-D03·GS-D04·GS-D06) — 카탈로그 검사 V-19~V-24, SQL·Clean-room·색 V-30~V-32. `ScreenDefLoader.Load`가 기본값 토큰 문법(설계서 5.5)을 V-03으로 보고. `ReadOnlyRule`에 `Source` 추가 (아직 배포 전이라 소비자 조치 없음)
- Added: `FieldModeResolver.Resolve`, `FormState`, `FieldState` (GS-D07). `ScreenDefLoader.Load`가 구조 검사 V-04~V-18도 보고 (GS-D03·GS-D05, lockWhen 필드는 D-4). 소비자 조치: 없음
- Changed: 화면 정의(TOON) 계약을 v0.2 스키마로 (문서만, Addendum A-44) — consumer-contract 4·6장. `Quro.Grid.Definition`·`<QuroGrid Definition>`은 구현 예정이라 아직 API 변화 없음

## 0.1.0-alpha.1 — 2026-10-29
첫 배포. `Quro.Grid.Data`, `Quro.Grid` (P0 + P1 전체). `Quro.Grid.Definition`은 아직 없음 (I-02)
- Added: 모든 공개 API에 XML 문서 주석 (IntelliSense)
- Added: `docs/integration/consumer-contract.md` 초안
- Added: 헤더 필터 (GS-071~GS-073, A-40) — `Filters`, `SetFilters`, `ClearFilters`, `OnFilterChanged`, `ColumnFilter`, `FilterChangedArgs`, `GridItemsRequest.Filters`, `GridExportRequest.Filters`, 리소스 키 `quro.filter.*`. 소비자 조치: 페이징 화면의 `ItemsProvider`는 `request.Filters`를 조회 조건에 반영해야 한다 (반영하지 않으면 필터가 무시된 결과가 보인다)
- Fixed: 페이징 모드에서 정렬·필터를 바꾼 뒤 행이 다시 그려지지 않던 문제 (PR #25)
- Added: 그룹핑·소계 (GS-074·GS-075, A-42) — `SetGroupBy`, `ClearGroupBy`, `GroupColumns`, `ExpandAll`, `CollapseAll`, 리소스 키 `quro.group.*`, CSS `.quro-group-head-row`·`.quro-subtotal-row`. 메모리 모드만
- Added: CSV 내보내기 요청 (GS-079, A-43) — `ExportFormat` (`Xlsx`·`Csv`, JSON `"xlsx"`·`"csv"`), `GridExportRequest.Format` (기본 `Xlsx`), `GetExportRequest(ExportFormat format = Xlsx)`. 기존 호출은 그대로 xlsx. 소비자 조치: 저장 API가 `format`을 읽어 CSV를 만든다
- Changed: 라이선스 MIT (`LICENSE.md`, Addendum A-41) — `Directory.Build.props`의 `PackageLicenseExpression`도 `MIT`
