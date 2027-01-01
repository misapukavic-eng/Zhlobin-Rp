# Zhlobin RP — Unity Android starter

Это стартовый Unity-проект с процедурной тестовой городской сценой, управлением персонажем,
машиной и мобильными кнопками. Это **не готовая копия всего Жлобина**: реальные улицы,
дома, магазины и интерьеры нужно импортировать/создать отдельными пакетами 3D-ресурсов.
Геоданные OpenStreetMap используйте с соблюдением ODbL и атрибуцией.

## Открытие
1. Установите Unity Hub и Unity 6 LTS с Android Build Support (SDK/NDK + OpenJDK).
2. Откройте эту папку через Unity Hub.
3. Откройте `Assets/Scenes/Bootstrap.unity` (сцена создаётся автоматически при первом запуске редактора скриптом `Editor/SceneSetup.cs`).
4. Нажмите Play. На ПК: WASD, Space, E (войти/выйти из машины). На Android есть экранные кнопки.
5. Для Android выберите Android в Build Settings, включите IL2CPP и ARM64.

## GitHub Actions
Workflow: `.github/workflows/build.yml`.
Для сборки Unity через GameCI добавьте в Settings → Secrets and variables → Actions:
- `UNITY_LICENSE` — содержимое Unity license file (или activation request workflow по документации GameCI).
- `UNITY_EMAIL`
- `UNITY_PASSWORD`

Секреты не помещайте в код и не публикуйте. Условия лицензирования Unity зависят от вашего аккаунта.
Workflow собирает APK в `Builds/Android`.

## Структура
- `Assets/Scripts/` — игровой код.
- `Assets/Editor/SceneSetup.cs` — создаёт стартовую сцену и камеру.
- `Assets/Scenes/Bootstrap.unity` — стартовая сцена.
- `icon.svg` — иконка репозитория/веб-страницы; Unity Android icon задаётся отдельно в Player Settings.

## Что пока является прототипом
Город здесь процедурный и условный: сетка улиц, кварталы и простые здания. Реальные адреса,
точные контуры кварталов, фасады и интерьеры Жлобина не включены. Следующий этап — импорт
лицензионно совместимых геоданных и создание/замена зданий качественными моделями.
