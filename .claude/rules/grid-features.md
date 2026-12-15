---
paths:
  - "src/Quro.Grid/**"
  - "src/Quro.Grid.Sample/**"
  - "tests/**"
---

# QuroGrid 기능 규칙

## 셀 타입 (P0)
`Text`, `Number`, `Currency`, `Date`, `Combo`, `Check`, `Popup`, `Button`, `Mask`, `Image`, `Label` (A-56), `Link` (A-81)
- `Link`: 읽기 전용 `<a href>`. `Href` 템플릿의 `{필드}`를 행 값으로 채운다(URL 인코딩). 이동은 서버 호출 없이 브라우저가 하고 이탈 확인(A-20)을 거친다. Enter는 링크를 따라가고 셀 이동 없음.
- 편집 중인 셀 **하나에만** 에디터를 띄운다.
- `Currency`의 소수 자릿수는 통화 마스터를 따른다 (로캘과 분리). 통화 정보는 앱이 주입한다.
- `Popup`: 코드 입력 후 Tab → 1건 일치면 자동 확정, 복수면 팝업, **0건이면 팝업 없음**(2026-10-28, Spec 4.6과 다름). 0건 입력값은 잠정으로 확정하지 않고 편집 유지. F4는 항상 팝업.
- 기본 정렬 (A-72): 숫자(`Number`·`Currency`·숫자 필드의 `Text`·`Label`·`Link`) 오른쪽, `Check`·`Combo`·`Button`·`Image` 가운데, 나머지 왼쪽. `QuroColumn.Align`이 덮어쓴다. 헤더는 왼쪽.
- 세로 정렬 (A-77): `QuroColumn.VAlign`. 기본은 위쪽. 셀을 flex로 바꾸지 않고 `align-content`를 쓴다(`...`와 `text-align` 유지). 글자보다 높은 행에서만 보인다.
- 같은 값 합쳐 보이기 (A-78): `QuroColumn.MergeRepeated`. 표시만 합친다. 글자는 셀에 남기고 CSS로 숨긴다(복사·에디터·스크린 리더가 읽음). 합침 상태는 행의 렌더 키에 있어 이웃 편집 때 바뀐 행만 다시 그린다.
- 잘린 글자 툴팁 (A-79): JS만(서버 호출 없음). 포인터가 있는 동안만 `title`을 넣는다. 서버가 그린 `title`(`CellMark` 메시지)이 있으면 건드리지 않는다.
- 코드 목록·코드도움 데이터는 앱이 제공한다(`ICodeListSource`, `ILookupSource` 성격의 추상화 — 이름은 consumer-contract.md에서 확정). 그리드는 HTTP를 직접 호출하지 않는다.

## 키보드 맵 (P0)
Enter(확정·이동, 기본 오른쪽 O-05, 마지막 셀 새 행은 옵션·기본 끔), Shift+Enter(반대 방향, A-89), Ctrl+D(위 행 값 복사, 서버 1회 `FillDown`, A-89), Ctrl+Space(체크 열 토글, A-84), Tab/Shift+Tab, 화살표, F2(편집, 값 유지), 문자 입력(덮어쓰기), Esc(취소), Shift+화살표/드래그(범위 선택), Ctrl+C/V(엑셀 형식), Insert(행 추가), Ctrl+Delete(행 삭제), F4(코드도움).
그리드 옵션 `EditOnSelect`(A-58, 기본 끔): 셀에 서면 브라우저 에디터가 바로 열림(서버 호출 없음), 글자 전체 선택, 화살표는 셀 이탈, F2는 커서 모드, 바뀐 경우에만 셀 이탈 시 커밋.
그리드 파라미터 `RowReadOnly`(A-70, 앱 함수): 잠긴 행은 `ReadOnly` 열과 같고(셀 `aria-readonly`, 회색, 편집·붙여넣기 거부), 포커스·복사·Button/Image 클릭·행 삭제는 그대로.
그리드 파라미터 `ShowRowNumbers`(A-71, 기본 끔): 표시 전용 번호 열. 왼쪽 고정, 포커스 없음(화살표·Tab·클릭이 건너뜀), 복사·내보내기 제외.
그리드 파라미터 `ShowRowState`(A-74, 기본 끔): 표시 전용 상태 열(신규 `+`, 수정 `●`, 삭제 `−`). 왼쪽 고정, 번호 다음, 포커스 없음, 복사·내보내기 제외.
그리드 파라미터 `ShowCheckColumn`(A-84, 기본 끔): 상태 열 다음 고정 체크 칸. 체크는 화면 상태(값·행 상태·Undo 무관, `Load`가 비움). 포커스 없음, 클릭·Ctrl+Space로 토글. 행 배지 `RowBadge`·행 표시 `SetRowMark`는 상태 열에 그린다(A-83, 행 표시 > 배지 > 편집 상태).
그리드 파라미터 `NewRowPlaceholderKey`(A-88, 기본 없음): 마지막 행 아래 입력 행(행 키 0, DataSet 행 아님). 값을 확정하면 `AddRow`처럼 행을 만들고 값을 넣는다(Undo 한 단계). 행 키 0을 받는 서버 진입점은 모두 이 행을 따로 처리한다. 페이징·트리·그룹핑에는 없음.
비어 있는 필수 편집 셀은 `quro-required`(A-82). `QuroColumn.ButtonEnabled` false면 `aria-disabled`, 이벤트 없음(A-85). `ShowEditMark`(✎, A-90), `ColumnLines`(기본 켬, A-90), 합계 행은 아래 고정(A-90).
그리드 파라미터 `TreeKeyField`·`TreeParentField`(A-61): 트리 모드. 토글 클릭, Ctrl+→ 펼침, Ctrl+← 접기(행의 어느 셀에서나, 서버 1회). 그냥 ←→는 셀 이동. Insert는 형제, Ctrl+Insert는 자식, Ctrl+Delete는 하위까지 삭제. 토글 글자는 CSS로 그려 셀 글자에 넣지 않는다(에디터·복사가 셀 글자를 읽음).

## 다국어 · 로캘
- 헤더·메시지는 하드코딩하지 않고 **리소스 키**(`HeaderKey`). 리소스 해석은 앱의 `IStringLocalizer`로.
- 표시는 사용자 `CultureInfo`, 저장 값은 언어 무관 형식(ISO 날짜, 소수점 `.`).
- 붙여넣기는 사용자 로캘로 해석한다 (`1.234,5` vs `1,234.5`).

## Minus 재고 표시 (Spec 4.9 개정)
- 재고 판정·셀 오류·저장 차단은 **앱**이 한다. 그리드는 판정하지 않는다.
- 그리드는 앱이 `SetCellMark(row, field, CellMark(Error|Warning, 리소스 키))`로 지정한 셀을 색과 툴팁으로 그린다.

## 합계 · 계산
- 합계(`summary`)는 그리드 기능. 행 변경 시 재계산.
- `Aggregate` (A-76): `Sum`, `Count`, `Avg`, `Min`, `Max`. 합계 행과 소계 행이 같은 규칙. 맞지 않는 조합은 빈칸(예외 없음). 페이징 그리드는 `Sum`만 표시.
- 그리드는 식을 평가하지 않는다 (A-44 ④·A-59). 저장할 계산(금액)은 앱이 `OnCellValueChanged`에서 한다. 표시 전용 계산 열은 앱 함수 `Compute`, 조건부 스타일은 앱 함수 `CellStyle`.

## 이벤트 API
`OnCellValueChanging`(취소 가능), `OnCellValueChanged`, `OnRowAdding`/`OnRowAdded`, `OnRowDeleting`(취소 가능), `OnPopupRequested`, `OnPasting`(취소 가능), `OnSelectionChanged`, `OnCellButtonClick`, `OnCellClick`(Image 셀만, A-56), `OnCheckedChanged`(체크 열, A-84)

## v1 범위 외
그리드가 평가하는 셀 수식, 피벗, 인쇄 레이아웃, 본문 셀 병합(colspan·rowspan. 표시만 합치는 `MergeRepeated`는 A-78), 행 끌어 놓기 순서 변경. 요청이 오면 Spec 범위 밖임을 알린다. 트리 그리드는 v1 포함 (A-61).

## 성능 목표 (초안, 벤치로 확정)
| 항목 | 목표 |
|---|---|
| 셀 이동 키 반응 | 서버 왕복 없이 즉시 |
| 셀 편집 커밋 왕복 | 150ms 이하 (사내망) |
| 10,000행 조회 후 첫 화면 | 1초 이하 (서버 페이징) |
| 500행 × 10열 붙여넣기 | 2초 이하, 서버 호출 1회 |

성능에 영향을 주는 변경은 벤치 결과를 PR에 첨부한다.
