
# Приготовление чая 1

```mermaid
graph TD
    Start([Начало]) --> Boil[Кипячение воды]
    Boil --> Decision{Есть ли чай?}

    Decision -->|Да| Brew[Заварить чай]
    Decision -->|Нет| Buy[Купить чай]
    Buy --> Brew

    Brew --> Drink[Пить чай]
    Drink --> Finish([Конец])
```
# Заказ такси 1.2

```mermaid
sequenceDiagram
    title: Заказ такси через приложение

    participant Клиент
    participant Приложение
    participant Сервер
    participant Водитель

    Клиент->>Приложение: Вызов такси
    activate Приложение

    Приложение->>Сервер: Отправка запроса
    activate Сервер

    Сервер->>Водитель: Поиск свободного водителя
    activate Водитель

    Водитель-->>Сервер: Принятие заказа
    deactivate Водитель

    Сервер-->>Приложение: Уведомление о найденном водителе
    deactivate Сервер

    Приложение-->>Клиент: Водитель найден
    deactivate Приложение

    Note right of Водитель: Водитель едет к клиенту
    Водитель->>Клиент: Забирает клиента
```
# Задание 2.1: Диаграмма классов UML

```mermaid
classDiagram
    class Book {
        -String title
        -String author
        -String ISBN
        -Boolean isAvailable
        +checkOut()
        +returnBook()
    }

    class User {
        -String name
        -Integer userId
        -List~Book~ borrowedBooks
        +borrowBook(book)
        +returnBook(book)
    }

    class Library {
        -List~Book~ books
        -List~User~ users
        +addBook(book)
        +registerUser(user)
        +findBookByTitle(title)
    }

    User "*" -- "0..*" Book : borrows
    Library "1" o-- "*" Book : contains
    Library "1" o-- "*" User : manages
```
# Задание 2.2: Диаграмма Ганта
```mermaid
gantt
    title Диаграмма Ганта: Разработка мобильного приложения
    dateFormat  YYYY-MM-DD
    axisFormat %d/%m

    section Подготовка
    Анализ требований       :done,    des1, 2024-01-01, 5d
    Планирование проекта    :done,    des2, after des1, 2d

    section Дизайн
    Прототипирование        :active,  des3, after des2, 5d
    UI/UX дизайн           :         des4, after des3, 2d

    section Разработка
    Фронтенд               :         des5, after des4, 10d
    Бэкенд                 :         des6, after des2, 12d

    section Тестирование
    Интеграционное тестирование :    des7, after des5, 3d
    Пользовательское тестирование :  des8, after des7, 2d
```
# Задание 3.1: Архитектура приложения
```mermaid
graph TB
    subgraph "Frontend"
        A[React] --> B[Redux]
        A --> C[React Router]
    end

    subgraph "Backend"
        D[Node.js] --> E[Express]
        E --> F[MongoDB]
    end

    subgraph "Внешние сервисы"
        G[Stripe]
        H[SendGrid]
    end

    A --> E
    B --> E
    E --> G
    E --> H

    style A fill:#61dafb
    style D fill:#68a063
    style G fill:#635bff
    style H fill:#1a82e2
```


# Задание 3.2: Диаграмма состояний
```mermaid
stateDiagram-v2
    [*] --> Новый
    Новый --> Подтвержденный : подтвердить
    Новый --> Отмененный : отменить

    state Подтвержденный {
        [*] --> ОжидаетОплаты
        ОжидаетОплаты --> Оплаченный : оплатить
        ОжидаетОплаты --> Отмененный : отменить

        state Оплаченный {
            [*] --> ОбработкаПлатежа
            ОбработкаПлатежа --> Успешно : успех
            ОбработкаПлатежа --> Неудача : ошибка
            Неудача --> ОжидаетОплаты : повторить
        }
    }

    Оплаченный --> Отправленный : отправить
    Отправленный --> Доставленный : доставить
    Отправленный --> Возвращенный : вернуть
    Доставленный --> [*] : завершить
    Отмененный --> [*]
    Возвращенный --> [*]
```


# Задание 4.1: User Journey Map
```mermaid
journey
    title Покупка билетов в кино
    section Поиск фильма
      Просмотр афиши: 5: Пользователь
      Выбор фильма: 4: Пользователь
    section Выбор сеанса
      Выбор времени: 4: Пользователь
      Выбор кинотеатра: 5: Пользователь
    section Выбор мест
      Выбор удобных мест: 5: Пользователь
      Проверка схемы зала: 4: Пользователь
    section Оплата
      Ввод данных: 3: Пользователь
      Подтверждение: 4: Пользователь
    section Получение билетов
      Получение на email: 5: Пользователь
      Сохранение на телефон: 5: Пользователь
```

# Задание 4.2: ER-диаграмма базы данных
```mermaid
erDiagram
    USERS {
        int id PK
        string name
        string email
        datetime created_at
    }

    POSTS {
        int id PK
        string content
        int author_id FK
        datetime created_at
    }

    COMMENTS {
        int id PK
        string content
        int post_id FK
        int author_id FK
        datetime created_at
    }

    LIKES {
        int user_id PK,FK
        int post_id PK,FK
        datetime created_at
    }

    SUBSCRIPTIONS {
        int follower_id PK,FK
        int following_id PK,FK
        datetime created_at
    }

    USERS ||--o{ POSTS : "создает"
    USERS ||--o{ COMMENTS : "оставляет"
    POSTS ||--o{ COMMENTS : "имеет"
    USERS ||--o{ LIKES : "ставит"
    POSTS ||--o{ LIKES : "получает"
    USERS ||--o{ SUBSCRIPTIONS : "подписывается"
    SUBSCRIPTIONS }o--|| USERS : "подписан на"
```


# Задание 5: Полная документация про

```mermaid
flowchart TD
    Start[Начало] --> Browse[Просмотр ресторанов]
    Browse --> Choose[Выбор ресторана]
    Choose --> Menu[Просмотр меню]
    Menu --> Cart{Добавить в корзину}

    Cart --> More{Продолжить выбор?}
    More -- Да --> Menu
    More -- Нет --> Checkout[Оформление заказа]

    Checkout --> DeliveryType{Тип доставки}
    DeliveryType -- Доставка --> Address[Указать адрес]
    DeliveryType -- Самовывоз --> Pickup[Выбрать время]

    Address --> PaymentMethod{Способ оплаты}
    Pickup --> PaymentMethod

    PaymentMethod -- Карта --> Card[Ввести данные карты]
    PaymentMethod -- Наличные --> Cash[Подготовить наличные]

    Card --> Confirm[Подтверждение заказа]
    Cash --> Confirm

    Confirm --> Process[Обработка заказа]
    Process --> Restaurant[Ресторан готовит заказ]
    Restaurant --> Delivery[Курьер забирает заказ]
    Delivery --> EnRoute[Доставка клиенту]
    EnRoute --> Delivered[Заказ доставлен]
    Delivered --> Feedback[Оценка заказа]
    Feedback --> End[Конец]

    style Start fill:#4CAF50
    style End fill:#4CAF50
    style Restaurant fill:#FF9800
    style Delivered fill:#2196F3
```

# Задание 6: Круговая диагамма
```mermaid
pie title Рынок автомобилей в России (2024)
    "Иномарки" : 45
    "Отечественные" : 35
    "Совместное производство" : 20
```