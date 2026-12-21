import { createContext, useContext, useState } from "react";

// Языки: ru - русский (основной), tg - тоҷикӣ, en - English
export const LANGS = [
  ["ru", "RU"],
  ["tg", "TJ"],
  ["en", "EN"],
];

// Ключ - русский текст. Если перевода нет, показывается русский.
const dict = {
  tg: {
    "Выйти": "Баромадан",
    "Уборка": "Тозакунӣ",
    "Все номера убраны.": "Ҳамаи ҳуҷраҳо тоза шудаанд.",
    "Убрано": "Тоза шуд",
    "Номера отеля": "Ҳуҷраҳои меҳмонхона",
    "Типы номеров": "Навъҳои ҳуҷра",
    "Типов номеров пока нет.": "Ҳоло навъи ҳуҷра нест.",
    "Свободные номера на даты": "Ҳуҷраҳои холӣ аз рӯи сана",
    "Найти": "Ҷустуҷӯ",
    "На эти даты свободных номеров нет.": "Барои ин санаҳо ҳуҷраи холӣ нест.",
    "ФИО": "Ному насаб",
    "Телефон": "Телефон",
    "Паспорт": "Шиноснома",
    "Поиск по имени": "Ҷустуҷӯ аз рӯи ном",
    "Гости": "Меҳмонон",
    "Отмена": "Бекор кардан",
    "Назад": "Ба қафо",
    "Вперёд": "Пеш",
    "Гостей нет.": "Меҳмон нест.",
    "Изменить": "Тағйир додан",
    "Удалить": "Нест кардан",
    "Имя": "Ном",
    "Телефон, например +992901234567": "Телефон, масалан +992901234567",
    "Пароль": "Рамз",
    "Номера, гости и брони в одном месте.": "Ҳуҷраҳо, меҳмонон ва брон дар як ҷо.",
    "Пароль: минимум 6 символов, заглавная и строчная буква, цифра и один спецсимвол (например !).":
      "Рамз: ҳадди аққал 6 аломат, ҳарфи калон ва хурд, рақам ва як аломати махсус (масалан !).",
    "Нет аккаунта? Зарегистрироваться как гость": "Ҳисоб надоред? Ҳамчун меҳмон сабти ном шавед",
    "Назад ко входу": "Бозгашт ба вуруд",
    "Телефон сотрудника": "Телефони корманд",
    "Отчёты": "Ҳисоботҳо",
    "Нет.": "Нест.",
    "Номер": "Ҳуҷра",
    "Этаж": "Ошёна",
    "Состояние": "Ҳолат",
    "Гость": "Меҳмон",
    "Должники": "Қарздорон",
    "Долгов нет.": "Қарз нест.",
    "Сейчас в отеле": "Ҳоло дар меҳмонхона",
    "Гостей: {count}": "Меҳмонон: {count}",
    "Сейчас никто не проживает.": "Ҳоло касе зиндагӣ намекунад.",
    "Выручка по типам номеров": "Даромад аз рӯи навъи ҳуҷраҳо",
    "броней {count}, ночей {nights}, выручка {sum}": "брон {count}, шаб {nights}, даромад {sum}",
    "Статистика": "Омор",
    "Проживаний": "Истиқоматҳо",
    "Ночей": "Шабҳо",
    "Потрачено": "Сарф шуд",
    "Последний выезд": "Баромадани охирин",
    "Свободных номеров нет.": "Ҳуҷраи холӣ нест.",
    "Выселений": "Баромадан",
    "Проживание": "Истиқомат",
    "Всего": "Ҳамагӣ",
    "по выселениям": "аз рӯи баромадан",
    "Можно бронировать": "Метавон брон кард",
    "Ждёт горничную": "Хизматгорро интизор аст",
    "Выручка и услуги за период": "Даромад ва хизматрасонӣ барои давра",
    "Показать": "Нишон додан",
    "Изменить цену": "Тағйири нарх",
    "Роль сотрудника": "Нақши корманд",
    "Назначить": "Таъин кардан",
    "Загрузка...": "Боргирӣ...",
    "Услуги": "Хизматҳо",
    "Услуг нет.": "Хизмат нест.",
    "Услуга": "Хизмат",
    "Кол-во": "Миқдор",
    "Цена": "Нарх",
    "Убрать": "Бардоштан",
    "Добавить услугу": "Илова кардани хизмат",
    "Даты": "Санаҳо",
    "Изменить даты": "Тағйири санаҳо",
    "Переселить в другой номер": "Ба ҳуҷраи дигар кӯчонидан",
    "Выберите номер": "Ҳуҷраро интихоб кунед",
    "Переселить": "Кӯчонидан",
    "Счёт": "Ҳисоб",
    "История статусов": "Таърихи ҳолатҳо",
    "Закрыть": "Пӯшидан",
    "Поиск гостя по имени": "Ҷустуҷӯи меҳмон аз рӯи ном",
    "Брони": "Брон",
    "Рассчитать цену": "Ҳисоби нарх",
    "Забронировать": "Брон кардан",
    "Все статусы": "Ҳамаи ҳолатҳо",
    "Броней нет.": "Брон нест.",
    "Подробнее": "Муфассал",
    "Подтвердить": "Тасдиқ кардан",
    "Отменить": "Бекор кардан",
    "Заселить": "Ҷойгир кардан",
    "Оплата нал.": "Пардохт (нақд)",
    "Оплата картой": "Пардохт бо корт",
    "Не приехал": "Наомад",
    "Выселить": "Баровардан",
    "Номер комнаты": "Рақами ҳуҷра",
    "Номера": "Ҳуҷраҳо",
    "Добавить": "Илова кардан",
    "Номеров пока нет. Добавьте первый в форме выше.": "Ҳоло ҳуҷра нест. Аввалинро дар шакли боло илова кунед.",
    "за ночь": "барои як шаб",
    "Нужна уборка": "Тозакунӣ лозим",
    "Не активен": "Фаъол нест",
    "Готов": "Омода",
    "Название": "Ном",
    "Услуг пока нет. Добавьте первую в форме выше.": "Ҳоло хизмат нест. Аввалинро дар шакли боло илова кунед.",
    "Удалить гостя?": "Меҳмонро нест мекунед?",
    "Сохранить": "Нигоҳ доштан",
    "Ошибка входа": "Хатои вуруд",
    "Ошибка регистрации": "Хатои сабти ном",
    "Вход": "Вуруд",
    "Регистрация гостя": "Сабти номи меҳмон",
    "Войти": "Ворид шудан",
    "Зарегистрироваться": "Сабти ном",
    "нужна": "лозим",
    "Новое количество": "Миқдори нав",
    "Сумма оплаты": "Маблағи пардохт",
    "Удалить бронь?": "Бронро нест мекунед?",
    "Удалить номер?": "Ҳуҷраро нест мекунед?",
    "Отключить": "Хомӯш кардан",
    "Включить": "Фаъол кардан",
    "Новая цена": "Нархи нав",
    "Удалить услугу?": "Хизматро нест мекунед?",
    "Активна": "Фаъол",
    "Отключена": "Хомӯш",
    "Этаж {n}": "Ошёнаи {n}",
    "Мест: {n}": "Ҷой: {n}",
    "{price} за ночь": "{price} барои як шаб",
    "Этаж {floor}, мест: {n}": "Ошёнаи {floor}, ҷой: {n}",
    "Страница {page} из {total}": "Саҳифаи {page} аз {total}",
    "Паспорт: {n}": "Шиноснома: {n}",
    "Загрузка на {date}: занято {busy} из {all} номеров ({percent}%)": "Бор барои {date}: {busy} аз {all} ҳуҷра банд аст ({percent}%)",
    "Заезды на {date}": "Воридшавӣ дар {date}",
    "Выезды на {date}": "Баромадан дар {date}",
    "Состояние номеров на {date}": "Ҳолати ҳуҷраҳо дар {date}",
    "Номер {n}": "Ҳуҷраи {n}",
    "Бронь №{id}, номер {room}, {guest} ({phone}): долг {debt} из {total}": "Брони №{id}, ҳуҷра {room}, {guest} ({phone}): қарз {debt} аз {total}",
    "Выселений: {count}. Проживание: {rooms}. Услуги: {services}. Всего: {total}.": "Баромадан: {count}. Истиқомат: {rooms}. Хизматҳо: {services}. Ҳамагӣ: {total}.",
    "заказано {count}, выручка {sum}": "фармуда шуд {count}, даромад {sum}",
    "{price} за ночь, мест: {n}": "{price} барои як шаб, ҷой: {n}",
    "Новая цена за ночь для {name}": "Нархи нави як шаб барои {name}",
    "Бронь №{id}: номер {room}, {guest}": "Брони №{id}: ҳуҷра {room}, {guest}",
    "Статус: {status}. Сумма: {total}. Цена за ночь: {price}.": "Ҳолат: {status}. Маблағ: {total}. Нархи як шаб: {price}.",
    "Проживание: {nights} ноч. x {price} = {rooms}. Услуги: {services}. Всего: {total}. Оплачено: {paid}. Долг: {debt}.":
      "Истиқомат: {nights} шаб x {price} = {rooms}. Хизматҳо: {services}. Ҳамагӣ: {total}. Пардохт шуд: {paid}. Қарз: {debt}.",
    "Ночей: {nights}, всего: {total}": "Шабҳо: {nights}, ҳамагӣ: {total}",
    ", номер свободен": ", ҳуҷра холӣ аст",
    ", номер занят на эти даты": ", ҳуҷра дар ин санаҳо банд аст",
    "Бронь №{id}": "Брони №{id}",
    "Этаж {floor} · мест: {n}": "Ошёнаи {floor} · ҷой: {n}",
    "Заезд": "Санаи воридшавӣ",
    "Выезд": "Санаи баромадан",
    "Гостей": "Нафар",
    "Поиск гостя": "Ҷустуҷӯи меҳмон",
    "Ожидает": "Интизор",
    "Подтверждена": "Тасдиқ шуд",
    "Заселён": "Ҷойгир шуд",
    "Выехал": "Баромад",
    "Отменена": "Бекор шуд",
    "Не приехал (no-show)": "Наомад",
    "Выберите": "Интихоб кунед",
    "Дата заезда обязательна": "Санаи воридшавӣ ҳатмист",
    "Укажите даты заезда и выезда": "Санаҳои воридшавӣ ва баромадро нишон диҳед",
    "Выезд должен быть позже заезда": "Санаи баромадан бояд баъд аз воридшавӣ бошад",
    "Выберите номер и гостя": "Ҳуҷра ва меҳмонро интихоб кунед",
    "Мои брони": "Бронҳои ман",
    "У вас пока нет броней.": "Шумо ҳоло брон надоред.",
    "Итого: {total} за {nights} ноч.": "Ҳамагӣ: {total} барои {nights} шаб.",
    "Заказать услугу": "Фармоиши хизмат",
    "Услуги можно заказать после заселения.": "Хизматро баъд аз ҷойгиршавӣ фармудан мумкин аст.",
    "Заявка отправлена. Сотрудник отеля подтвердит бронь.": "Дархост фиристода шуд. Корманди меҳмонхона бронро тасдиқ мекунад.",
    "Отменить бронь?": "Бронро бекор мекунед?",
    "Услуга заказана.": "Хизмат фармуда шуд.",
    "Загрузка отеля": "Бори меҳмонхона",
    "Заезды": "Воридшавӣ",
    "Выезды": "Баромадан",
    "Выручка за 7 дней": "Даромад барои 7 рӯз",
    "Долг: {sum}": "Қарз: {sum}",
    "{busy} из {all} номеров": "{busy} аз {all} ҳуҷра",
    "Выручка по дням": "Даромад аз рӯи рӯзҳо",
    "Загрузка по дням, %": "Бор аз рӯи рӯзҳо, %",
    "Последние 7 дней": "7 рӯзи охир",
    "Заезды и выезды": "Воридшавӣ ва баромадан",
    "Популярные услуги": "Хизматҳои маъмул",
    "Нет данных.": "Маълумот нест.",
    "Оплачено": "Пардохт шуд",
    "Оплачено {paid} из {total}": "Пардохт шуд {paid} аз {total}",
    "Оплатить картой": "Бо корт пардохт кардан",
    "Оплатить наличными": "Бо нақд пардохт кардан",
    "Оплата принята.": "Пардохт қабул шуд.",
    "Услуги отеля": "Хизматҳои меҳмонхона",
    "Заказать": "Фармудан",
    "Заказать в брони": "Фармоиш дар брони",
    "Занят": "Банд",
    "Забронирован": "Брон шудааст",
    "Свободен": "Холӣ",
    "Отключён": "Хомӯш",
    "Состояние на дату": "Ҳолат дар сана",
  },
  en: {
    "Выйти": "Log out",
    "Уборка": "Cleaning",
    "Все номера убраны.": "All rooms are clean.",
    "Убрано": "Cleaned",
    "Номера отеля": "Hotel rooms",
    "Типы номеров": "Room types",
    "Типов номеров пока нет.": "No room types yet.",
    "Свободные номера на даты": "Available rooms for dates",
    "Найти": "Search",
    "На эти даты свободных номеров нет.": "No rooms available for these dates.",
    "ФИО": "Full name",
    "Телефон": "Phone",
    "Паспорт": "Passport",
    "Поиск по имени": "Search by name",
    "Гости": "Guests",
    "Отмена": "Cancel",
    "Назад": "Back",
    "Вперёд": "Next",
    "Гостей нет.": "No guests.",
    "Изменить": "Edit",
    "Удалить": "Delete",
    "Имя": "Name",
    "Телефон, например +992901234567": "Phone, e.g. +992901234567",
    "Пароль": "Password",
    "Номера, гости и брони в одном месте.": "Rooms, guests and bookings in one place.",
    "Пароль: минимум 6 символов, заглавная и строчная буква, цифра и один спецсимвол (например !).":
      "Password: at least 6 characters, an uppercase and a lowercase letter, a digit and one special character (e.g. !).",
    "Нет аккаунта? Зарегистрироваться как гость": "No account? Register as a guest",
    "Назад ко входу": "Back to login",
    "Телефон сотрудника": "Staff phone",
    "Отчёты": "Reports",
    "Нет.": "None.",
    "Номер": "Room",
    "Этаж": "Floor",
    "Состояние": "Status",
    "Гость": "Guest",
    "Должники": "Debtors",
    "Долгов нет.": "No debts.",
    "Сейчас в отеле": "Currently in the hotel",
    "Гостей: {count}": "Guests: {count}",
    "Сейчас никто не проживает.": "Nobody is staying right now.",
    "Выручка по типам номеров": "Revenue by room type",
    "броней {count}, ночей {nights}, выручка {sum}": "bookings {count}, nights {nights}, revenue {sum}",
    "Статистика": "Statistics",
    "Проживаний": "Stays",
    "Ночей": "Nights",
    "Потрачено": "Spent",
    "Последний выезд": "Last check-out",
    "Свободных номеров нет.": "No rooms available.",
    "Выселений": "Check-outs",
    "Проживание": "Stays",
    "Всего": "Total",
    "по выселениям": "by check-outs",
    "Можно бронировать": "Available to book",
    "Ждёт горничную": "Waiting for housekeeper",
    "Выручка и услуги за период": "Revenue and services for a period",
    "Показать": "Show",
    "Изменить цену": "Change price",
    "Роль сотрудника": "Staff role",
    "Назначить": "Assign",
    "Загрузка...": "Loading...",
    "Услуги": "Services",
    "Услуг нет.": "No services.",
    "Услуга": "Service",
    "Кол-во": "Qty",
    "Цена": "Price",
    "Убрать": "Remove",
    "Добавить услугу": "Add service",
    "Даты": "Dates",
    "Изменить даты": "Change dates",
    "Переселить в другой номер": "Move to another room",
    "Выберите номер": "Choose a room",
    "Переселить": "Move",
    "Счёт": "Invoice",
    "История статусов": "Status history",
    "Закрыть": "Close",
    "Поиск гостя по имени": "Search guest by name",
    "Брони": "Bookings",
    "Рассчитать цену": "Calculate price",
    "Забронировать": "Book",
    "Все статусы": "All statuses",
    "Броней нет.": "No bookings.",
    "Подробнее": "Details",
    "Подтвердить": "Confirm",
    "Отменить": "Cancel",
    "Заселить": "Check in",
    "Оплата нал.": "Pay cash",
    "Оплата картой": "Pay by card",
    "Не приехал": "No-show",
    "Выселить": "Check out",
    "Номер комнаты": "Room number",
    "Номера": "Rooms",
    "Добавить": "Add",
    "Номеров пока нет. Добавьте первый в форме выше.": "No rooms yet. Add the first one in the form above.",
    "за ночь": "per night",
    "Нужна уборка": "Needs cleaning",
    "Не активен": "Inactive",
    "Готов": "Ready",
    "Название": "Name",
    "Услуг пока нет. Добавьте первую в форме выше.": "No services yet. Add the first one in the form above.",
    "Удалить гостя?": "Delete the guest?",
    "Сохранить": "Save",
    "Ошибка входа": "Login error",
    "Ошибка регистрации": "Registration error",
    "Вход": "Login",
    "Регистрация гостя": "Guest registration",
    "Войти": "Log in",
    "Зарегистрироваться": "Register",
    "нужна": "needed",
    "Новое количество": "New quantity",
    "Сумма оплаты": "Payment amount",
    "Удалить бронь?": "Delete the booking?",
    "Удалить номер?": "Delete the room?",
    "Отключить": "Disable",
    "Включить": "Enable",
    "Новая цена": "New price",
    "Удалить услугу?": "Delete the service?",
    "Активна": "Active",
    "Отключена": "Disabled",
    "Этаж {n}": "Floor {n}",
    "Мест: {n}": "Beds: {n}",
    "{price} за ночь": "{price} per night",
    "Этаж {floor}, мест: {n}": "Floor {floor}, beds: {n}",
    "Страница {page} из {total}": "Page {page} of {total}",
    "Паспорт: {n}": "Passport: {n}",
    "Загрузка на {date}: занято {busy} из {all} номеров ({percent}%)": "Occupancy on {date}: {busy} of {all} rooms taken ({percent}%)",
    "Заезды на {date}": "Arrivals on {date}",
    "Выезды на {date}": "Departures on {date}",
    "Состояние номеров на {date}": "Room status on {date}",
    "Номер {n}": "Room {n}",
    "Бронь №{id}, номер {room}, {guest} ({phone}): долг {debt} из {total}": "Booking #{id}, room {room}, {guest} ({phone}): debt {debt} of {total}",
    "Выселений: {count}. Проживание: {rooms}. Услуги: {services}. Всего: {total}.": "Check-outs: {count}. Stays: {rooms}. Services: {services}. Total: {total}.",
    "заказано {count}, выручка {sum}": "ordered {count}, revenue {sum}",
    "{price} за ночь, мест: {n}": "{price} per night, beds: {n}",
    "Новая цена за ночь для {name}": "New price per night for {name}",
    "Бронь №{id}: номер {room}, {guest}": "Booking #{id}: room {room}, {guest}",
    "Статус: {status}. Сумма: {total}. Цена за ночь: {price}.": "Status: {status}. Total: {total}. Price per night: {price}.",
    "Проживание: {nights} ноч. x {price} = {rooms}. Услуги: {services}. Всего: {total}. Оплачено: {paid}. Долг: {debt}.":
      "Stay: {nights} nights x {price} = {rooms}. Services: {services}. Total: {total}. Paid: {paid}. Debt: {debt}.",
    "Ночей: {nights}, всего: {total}": "Nights: {nights}, total: {total}",
    ", номер свободен": ", room is available",
    ", номер занят на эти даты": ", room is taken for these dates",
    "Бронь №{id}": "Booking #{id}",
    "Этаж {floor} · мест: {n}": "Floor {floor} · beds: {n}",
    "Заезд": "Check-in",
    "Выезд": "Check-out",
    "Гостей": "Guests",
    "Поиск гостя": "Find guest",
    "Ожидает": "Pending",
    "Подтверждена": "Confirmed",
    "Заселён": "Checked in",
    "Выехал": "Checked out",
    "Отменена": "Cancelled",
    "Не приехал (no-show)": "No-show",
    "Выберите": "Choose",
    "Дата заезда обязательна": "Check-in date is required",
    "Укажите даты заезда и выезда": "Enter check-in and check-out dates",
    "Выезд должен быть позже заезда": "Check-out must be later than check-in",
    "Выберите номер и гостя": "Choose a room and a guest",
    "Мои брони": "My bookings",
    "У вас пока нет броней.": "You have no bookings yet.",
    "Итого: {total} за {nights} ноч.": "Total: {total} for {nights} nights.",
    "Заказать услугу": "Order service",
    "Услуги можно заказать после заселения.": "Services can be ordered after check-in.",
    "Заявка отправлена. Сотрудник отеля подтвердит бронь.": "Request sent. Hotel staff will confirm the booking.",
    "Отменить бронь?": "Cancel the booking?",
    "Услуга заказана.": "Service ordered.",
    "Загрузка отеля": "Hotel occupancy",
    "Заезды": "Arrivals",
    "Выезды": "Departures",
    "Выручка за 7 дней": "Revenue, 7 days",
    "Долг: {sum}": "Debt: {sum}",
    "{busy} из {all} номеров": "{busy} of {all} rooms",
    "Выручка по дням": "Revenue by day",
    "Загрузка по дням, %": "Occupancy by day, %",
    "Последние 7 дней": "Last 7 days",
    "Заезды и выезды": "Arrivals and departures",
    "Популярные услуги": "Popular services",
    "Нет данных.": "No data.",
    "Оплачено": "Paid",
    "Оплачено {paid} из {total}": "Paid {paid} of {total}",
    "Оплатить картой": "Pay by card",
    "Оплатить наличными": "Pay cash",
    "Оплата принята.": "Payment accepted.",
    "Услуги отеля": "Hotel services",
    "Заказать": "Order",
    "Заказать в брони": "Order in booking",
    "Занят": "Occupied",
    "Забронирован": "Booked",
    "Свободен": "Free",
    "Отключён": "Disabled",
    "Состояние на дату": "Status on date",
  },
};

// Статусы брони приходят с сервера на английском (Pending, CheckedIn...), русские названия:
const statusRu = {
  Pending: "Ожидает",
  Confirmed: "Подтверждена",
  CheckedIn: "Заселён",
  CheckedOut: "Выехал",
  Cancelled: "Отменена",
  NoShow: "Не приехал",
  Occupied: "Занят",
  Reserved: "Забронирован",
  Free: "Свободен",
  Disabled: "Отключён",
};
dict.tg["Не приехал"] = "Наомад";
dict.en["Не приехал"] = "No-show";

export function getLang() {
  try {
    return localStorage.getItem("lang") || "ru";
  } catch {
    return "ru";
  }
}

function fill(text, params) {
  if (!params) return text;
  return text.replace(/\{(\w+)\}/g, (all, name) => (params[name] !== undefined ? params[name] : all));
}

export function translate(lang, text, params) {
  const found = lang === "ru" ? text : dict[lang] && dict[lang][text];
  return fill(found || text, params);
}

// сегодняшняя дата по времени пользователя (не UTC), вид yyyy-mm-dd
export function isoDate(d = new Date()) {
  const m = String(d.getMonth() + 1).padStart(2, "0");
  const day = String(d.getDate()).padStart(2, "0");
  return d.getFullYear() + "-" + m + "-" + day;
}

// Дата 2026-12-20 -> 20.12.2026
export function fmtDate(value) {
  if (!value) return "";
  const [y, m, d] = String(value).slice(0, 10).split("-");
  return d + "." + m + "." + y;
}

// ---------- Ответы сервера (они приходят на английском) ----------
// {name} в шаблоне - любое значение, оно подставляется в перевод
const serverMessages = [
  ["Invalid login or password.", "Неверный телефон или пароль.", "Телефон ё рамз нодуруст аст."],
  ["Account is locked. Try again later.", "Аккаунт временно заблокирован. Попробуйте позже.", "Ҳисоб муваққатан басташудааст. Баъдтар кӯшиш кунед."],
  ["Login successful.", "Вход выполнен.", "Вуруд анҷом ёфт."],
  ["Phone number must contain from 9 to 15 digits.", "Телефон должен содержать от 9 до 15 цифр.", "Телефон бояд аз 9 то 15 рақам дошта бошад."],
  ["This phone number is already registered.", "Этот телефон уже зарегистрирован.", "Ин телефон аллакай сабт шудааст."],
  ["Phone {phone} is already registered.", "Телефон {phone} уже зарегистрирован.", "Телефони {phone} аллакай сабт шудааст."],
  ["Registered as a guest. Log in with your phone number.", "Вы зарегистрированы как гость. Войдите по номеру телефона.", "Шумо ҳамчун меҳмон сабт шудед. Бо рақами телефон ворид шавед."],
  ["Registered with the Housekeeper role.", "Сотрудник создан с ролью Housekeeper.", "Корманд бо нақши Housekeeper сохта шуд."],
  ["User not found.", "Пользователь не найден.", "Корбар ёфт нашуд."],
  ["Role {role} assigned.", "Роль {role} назначена.", "Нақши {role} таъин шуд."],
  ["Unauthorized. A valid JWT token is required.", "Нужно войти в систему.", "Лозим аст ба система ворид шавед."],
  ["Forbidden. Your role has no access to this endpoint.", "Нет доступа для вашей роли.", "Барои нақши шумо дастрасӣ нест."],
  ["Internal server error.", "Ошибка сервера. Попробуйте позже.", "Хатои сервер. Баъдтар кӯшиш кунед."],
  ["Invalid request.", "Неверный запрос.", "Дархости нодуруст."],
  ["Password has been changed.", "Пароль изменён.", "Рамз иваз шуд."],
  ["Guest registered.", "Гость добавлен.", "Меҳмон илова шуд."],
  ["Guest updated.", "Гость обновлён.", "Меҳмон навсозӣ шуд."],
  ["Guest deleted.", "Гость удалён.", "Меҳмон нест карда шуд."],
  ["Guest has reservations and cannot be deleted.", "У гостя есть брони, удалить нельзя.", "Меҳмон брон дорад, нест кардан мумкин нест."],
  ["Guest with id {id} not found.", "Гость №{id} не найден.", "Меҳмони №{id} ёфт нашуд."],
  ["Guest with id {id} not found.", "Гость №{id} не найден.", "Меҳмони №{id} ёфт нашуд."],
  ["Name is required.", "Укажите имя.", "Номро нависед."],
  ["Reservation created.", "Бронь создана.", "Брон сохта шуд."],
  ["Reservation deleted.", "Бронь удалена.", "Брон нест карда шуд."],
  ["Reservation with id {id} not found.", "Бронь №{id} не найдена.", "Брони №{id} ёфт нашуд."],
  ["Reservation has payments and cannot be deleted.", "По брони есть платежи, удалить нельзя.", "Брон пардохт дорад, нест кардан мумкин нест."],
  ["Reservation has an unpaid debt of {debt}. Check-out is not allowed.", "По брони есть долг {debt}. Выселить нельзя.", "Брон қарзи {debt} дорад. Баровардан мумкин нест."],
  ["Reservation marked as NoShow.", "Бронь отмечена как «Не приехал».", "Брон ҳамчун «Наомад» қайд шуд."],
  ["Only a Confirmed reservation can be marked as NoShow.", "«Не приехал» можно отметить только у подтверждённой брони.", "«Наомад»-ро танҳо барои брони тасдиқшуда қайд кардан мумкин аст."],
  ["NoShow is possible only after the check-in date has passed.", "«Не приехал» можно отметить только после даты заезда.", "«Наомад»-ро танҳо баъд аз санаи воридшавӣ қайд кардан мумкин аст."],
  ["Status changed to {newStatus}.", "Статус изменён.", "Ҳолат тағйир ёфт."],
  ["Transition {from} -> {to} is not allowed.", "Такой переход статуса невозможен.", "Чунин гузариши ҳолат имконнопазир аст."],
  ["Unknown status. Allowed: {list}", "Неизвестный статус.", "Ҳолати номаълум."],
  ["Use PUT /api/v1/reservations/{id}/no-show to mark a no-show.", "Отметьте «Не приехал» кнопкой в списке броней.", "«Наомад»-ро бо тугма дар рӯйхати брон қайд кунед."],
  ["Payment accepted.", "Оплата принята.", "Пардохт қабул шуд."],
  ["Payments are accepted only for CheckedIn reservations.", "Оплатить можно только после заселения.", "Пардохтро танҳо баъд аз ҷойгиршавӣ кардан мумкин аст."],
  ["Amount must be greater than 0.", "Сумма должна быть больше 0.", "Маблағ бояд аз 0 зиёд бошад."],
  ["Amount exceeds the debt ({debt}).", "Сумма больше долга ({debt}).", "Маблағ аз қарз ({debt}) зиёд аст."],
  ["Payment must be exactly equal to the debt ({debt}).", "Оплата должна быть ровно равна долгу ({debt}).", "Пардохт бояд айнан ба қарз ({debt}) баробар бошад."],
  ["Reservation is already paid.", "Бронь уже оплачена.", "Брон аллакай пардохт шудааст."],
  ["Unknown payment method. Allowed: {list}", "Неизвестный способ оплаты.", "Усули пардохти номаълум."],
  ["Payments are accepted only for Confirmed and CheckedIn reservations.", "Оплату можно принять только по подтверждённой или заселённой брони.", "Пардохтро танҳо барои брони тасдиқшуда ё ҷойгиршуда қабул кардан мумкин аст."],
  ["Room is already booked for the selected dates.", "Номер уже занят на выбранные даты.", "Ҳуҷра дар санаҳои интихобшуда банд аст."],
  ["Room is not active.", "Номер отключён.", "Ҳуҷра хомӯш аст."],
  ["Room needs cleaning. Mark it as cleaned before check-in.", "Номер нужно убрать перед заселением.", "Пеш аз ҷойгиркунӣ ҳуҷраро бояд тоза кард."],
  ["Room with id {id} not found.", "Номер №{id} не найден.", "Ҳуҷраи №{id} ёфт нашуд."],
  ["Room number {roomNumber} is already taken.", "Номер {roomNumber} уже существует.", "Ҳуҷраи {roomNumber} аллакай ҳаст."],
  ["RoomNumber is required.", "Укажите номер комнаты.", "Рақами ҳуҷраро нависед."],
  ["Room created.", "Номер добавлен.", "Ҳуҷра илова шуд."],
  ["Room updated.", "Номер обновлён.", "Ҳуҷра навсозӣ шуд."],
  ["Room deleted.", "Номер удалён.", "Ҳуҷра нест карда шуд."],
  ["Room type with id {id} not found.", "Тип номера №{id} не найден.", "Навъи ҳуҷраи №{id} ёфт нашуд."],
  ["Room type with id {id} does not exist.", "Тип номера №{id} не существует.", "Навъи ҳуҷраи №{id} вуҷуд надорад."],
  ["Room type updated.", "Тип номера обновлён.", "Навъи ҳуҷра навсозӣ шуд."],
  ["Room type name '{name}' is already used.", "Тип номера «{name}» уже есть.", "Навъи ҳуҷраи «{name}» аллакай ҳаст."],
  ["BasePrice must be greater than 0.", "Цена должна быть больше 0.", "Нарх бояд аз 0 зиёд бошад."],
  ["Capacity must be at least 1.", "Вместимость не меньше 1.", "Ҷой ҳадди аққал 1 бошад."],
  ["Cleaning status updated.", "Статус уборки обновлён.", "Ҳолати тозакунӣ навсозӣ шуд."],
  ["Service with id {id} not found.", "Услуга №{id} не найдена.", "Хизмати №{id} ёфт нашуд."],
  ["Service created.", "Услуга добавлена.", "Хизмат илова шуд."],
  ["Service updated.", "Услуга обновлена.", "Хизмат навсозӣ шуд."],
  ["Service deleted.", "Услуга удалена.", "Хизмат нест карда шуд."],
  ["Service added.", "Услуга добавлена к брони.", "Хизмат ба брон илова шуд."],
  ["Service removed.", "Услуга убрана.", "Хизмат бардошта шуд."],
  ["Service quantity updated.", "Количество обновлено.", "Миқдор навсозӣ шуд."],
  ["Service is not active.", "Услуга отключена.", "Хизмат хомӯш аст."],
  ["Services can be added only to a CheckedIn reservation.", "Услуги можно добавлять только к заселённой брони.", "Хизматро танҳо ба брони ҷойгиршуда илова кардан мумкин аст."],
  ["Services can be removed only from a CheckedIn reservation.", "Услуги можно убирать только из заселённой брони.", "Хизматро танҳо аз брони ҷойгиршуда бардоштан мумкин аст."],
  ["Service quantity can be changed only in a CheckedIn reservation.", "Количество можно менять только в заселённой брони.", "Миқдорро танҳо дар брони ҷойгиршуда тағйир додан мумкин аст."],
  ["Price must be greater than 0.", "Цена должна быть больше 0.", "Нарх бояд аз 0 зиёд бошад."],
  ["Quantity must be at least 1.", "Количество не меньше 1.", "Миқдор ҳадди аққал 1 бошад."],
  ["GuestsCount must be at least 1.", "Гостей должно быть не меньше 1.", "Шумораи меҳмонон ҳадди аққал 1 бошад."],
  ["GuestsCount must be between 1 and {max}.", "Гостей должно быть от 1 до {max}.", "Шумораи меҳмонон аз 1 то {max} бошад."],
  ["CheckOut must be later than CheckIn (at least one night).", "Выезд должен быть позже заезда (минимум одна ночь).", "Баромадан бояд баъд аз воридшавӣ бошад (ҳадди аққал як шаб)."],
  ["Check-out date must not be earlier than tomorrow.", "Дата выезда не раньше завтрашнего дня.", "Санаи баромадан на барвақттар аз фардо бошад."],
  ["Stay must last at least one night after check-in.", "После заезда нужно остаться минимум на одну ночь.", "Баъд аз воридшавӣ ҳадди аққал як шаб бояд монд."],
  ["Dates changed.", "Даты изменены.", "Санаҳо тағйир ёфтанд."],
  ["Room changed.", "Номер изменён.", "Ҳуҷра иваз шуд."],
  ["The reservation is already in this room.", "Бронь уже в этом номере.", "Брон аллакай дар ин ҳуҷра аст."],
  ["New room is not active.", "Новый номер отключён.", "Ҳуҷраи нав хомӯш аст."],
  ["New room is already booked for these dates.", "Новый номер занят на эти даты.", "Ҳуҷраи нав дар ин санаҳо банд аст."],
  ["New total amount is less than the amount already paid.", "Новая сумма меньше уже оплаченной.", "Маблағи нав аз пардохтшуда кам аст."],
  ["Invoice is available only for CheckedIn and CheckedOut reservations.", "Счёт есть только у заселённых и выехавших броней.", "Ҳисоб танҳо барои бронҳои ҷойгиршуда ва баромада ҳаст."],
  ["'dateFrom' must not be later than 'dateTo'.", "Дата «с» не может быть позже даты «по».", "Санаи «аз» аз санаи «то» дертар буда наметавонад."],
  ["'from' must not be later than 'to'.", "Дата «с» не может быть позже даты «по».", "Санаи «аз» аз санаи «то» дертар буда наметавонад."],
  ["MinPrice must not be greater than MaxPrice.", "Минимальная цена больше максимальной.", "Нархи ҳадди аққал аз ҳадди аксар зиёд аст."],
  // Ошибки пароля (Identity)
  ["Passwords must be at least {n} characters.", "Пароль: минимум {n} символов.", "Рамз: ҳадди аққал {n} аломат."],
  ["Passwords must have at least one uppercase ('A'-'Z').", "В пароле нужна заглавная буква.", "Дар рамз ҳарфи калон лозим аст."],
  ["Passwords must have at least one lowercase ('a'-'z').", "В пароле нужна строчная буква.", "Дар рамз ҳарфи хурд лозим аст."],
  ["Passwords must have at least one digit ('0'-'9').", "В пароле нужна цифра.", "Дар рамз рақам лозим аст."],
  ["Passwords must have at least one non alphanumeric character.", "В пароле нужен спецсимвол (например !).", "Дар рамз аломати махсус лозим аст (масалан !)."],
  ["Username '{name}' is already taken.", "Этот телефон уже зарегистрирован.", "Ин телефон аллакай сабт шудааст."],
];

function escapeRe(s) {
  return s.replace(/[.*+?^${}()|[\]\\]/g, "\\$&");
}

const patterns = serverMessages.map(([en, ru, tg]) => {
  const source = escapeRe(en).replace(/\\\{(\w+)\\\}/g, "(.+?)");
  const names = [...en.matchAll(/\{(\w+)\}/g)].map((m) => m[1]);
  return { re: new RegExp("^" + source + "$"), names, ru, tg };
});

function generic(lang, status) {
  const text = {
    ru: {
      0: "Нет связи с сервером. Запущен ли бэкенд?",
      400: "Проверьте введённые данные.",
      401: "Нужно войти.",
      403: "Нет доступа для вашей роли.",
      404: "Не найдено.",
      423: "Аккаунт временно заблокирован.",
      500: "Ошибка сервера. Попробуйте позже.",
      other: "Произошла ошибка.",
    },
    tg: {
      0: "Бо сервер алоқа нест. Оё бэкенд ба кор андохта шудааст?",
      400: "Маълумоти воридкардаро санҷед.",
      401: "Лозим аст ворид шавед.",
      403: "Барои нақши шумо дастрасӣ нест.",
      404: "Ёфт нашуд.",
      423: "Ҳисоб муваққатан басташудааст.",
      500: "Хатои сервер. Баъдтар кӯшиш кунед.",
      other: "Хато рӯй дод.",
    },
    en: {
      0: "No connection to the server. Is the backend running?",
      400: "Please check the entered data.",
      401: "Please log in.",
      403: "Your role has no access.",
      404: "Not found.",
      423: "The account is temporarily locked.",
      500: "Server error. Try again later.",
      other: "An error occurred.",
    },
  }[lang];
  return text[status] || text.other;
}


// Названия полей из ошибок проверки формы (RoomNumber: ...)
const fieldNames = {
  RoomNumber: ["Номер комнаты", "Рақами ҳуҷра"],
  RoomTypeId: ["Тип номера", "Навъи ҳуҷра"],
  Floor: ["Этаж", "Ошёна"],
  GuestsCount: ["Гостей", "Шумораи меҳмонон"],
  Quantity: ["Количество", "Миқдор"],
  Price: ["Цена", "Нарх"],
  BasePrice: ["Цена за ночь", "Нархи як шаб"],
  Capacity: ["Мест", "Ҷой"],
  Phone: ["Телефон", "Телефон"],
  FullName: ["Имя", "Ном"],
  Name: ["Название", "Ном"],
  Password: ["Пароль", "Рамз"],
  PassportNumber: ["Паспорт", "Шиноснома"],
  CheckInDate: ["Дата заезда", "Санаи воридшавӣ"],
  CheckOutDate: ["Дата выезда", "Санаи баромадан"],
  Amount: ["Сумма", "Маблағ"],
};

// Ошибки вида "Floor: The field Floor must be between -5 and 200."
function fieldError(lang, text) {
  const m = text.match(/^\$?\.?([\w.]+): (.*)$/);
  if (!m) return null;
  const key = m[1].split(".").pop();
  const names = fieldNames[key.charAt(0).toUpperCase() + key.slice(1)];
  const label = names ? names[lang === "ru" ? 0 : 1] : key;
  const ru = lang === "ru";
  let r;
  if ((r = m[2].match(/must be between (-?\d+) and (-?\d+)/)))
    return ru ? `Поле «${label}» должно быть от ${r[1]} до ${r[2]}.` : `Майдони «${label}» бояд аз ${r[1]} то ${r[2]} бошад.`;
  if ((r = m[2].match(/maximum length of '(\d+)'/)))
    return ru ? `Поле «${label}»: не больше ${r[1]} символов.` : `Майдони «${label}»: на зиёда аз ${r[1]} аломат.`;
  if ((r = m[2].match(/minimum length of '(\d+)'/)))
    return ru ? `Поле «${label}»: не меньше ${r[1]} символов.` : `Майдони «${label}»: на камтар аз ${r[1]} аломат.`;
  if (/could not be converted to System\.(Int32|Int64|Decimal|Double)/.test(m[2]))
    return ru ? `Поле «${label}»: введите число.` : `Майдони «${label}»: рақам нависед.`;
  if (/invalid value/.test(m[2]))
    return ru ? `Поле «${label}»: неверное значение.` : `Майдони «${label}»: қимати нодуруст.`;
  return null;
}

// Переводит сообщение сервера на выбранный язык
export function translateMessage(message, status) {
  const lang = getLang();
  if (!message) return status === 0 || status >= 400 ? generic(lang, status) : message;
  if (lang === "en") {
    // английский: оставляем ответ сервера, но проверки формы заменяем понятным текстом
    if (/is required|could not be converted|field is required/i.test(message)) return generic("en", 400);
    const first = message.split(/;\s*/).map((p) => p.replace(/^\$?\.?[\w.]+: /, "")).join(" ");
    if (/must be between|maximum length|minimum length/.test(message)) return first;
    return message;
  }

  const parts = String(message).split(/;\s*/);
  const out = [];
  for (const part of parts) {
    const text = part.trim();
    if (!text) continue;
    let done = null;
    for (const p of patterns) {
      const m = text.match(p.re);
      if (m) {
        const params = {};
        p.names.forEach((n, i) => (params[n] = m[i + 1]));
        done = fill(lang === "ru" ? p.ru : p.tg, params);
        break;
      }
    }
    if (!done) done = fieldError(lang, text);
    if (!done && /DateTime|date/i.test(text) && /could not be converted/i.test(text)) {
      done = lang === "ru" ? "Укажите корректную дату." : "Санаи дурустро нависед.";
    }
    if (!done && /is required|field is required/i.test(text)) {
      done = lang === "ru" ? "Заполните все обязательные поля." : "Ҳамаи майдонҳои ҳатмиро пур кунед.";
    }
    if (done && !out.includes(done)) out.push(done);
  }
  return out.length > 0 ? out.join(" ") : generic(lang, status);
}

const LangContext = createContext(null);

export function LangProvider({ children }) {
  const [lang, setLangState] = useState(getLang());

  function setLang(value) {
    try {
      localStorage.setItem("lang", value);
    } catch {
      // без сохранения язык работает до перезагрузки
    }
    document.documentElement.lang = value;
    setLangState(value);
  }

  const value = {
    lang,
    setLang,
    tr: (text, params) => translate(lang, text, params),
    st: (status) => translate(lang, statusRu[status] || status),
  };
  return <LangContext.Provider value={value}>{children}</LangContext.Provider>;
}

export function useLang() {
  return useContext(LangContext);
}

// Переключатель языка (RU / TJ / EN)
export function LangSwitch() {
  const { lang, setLang } = useLang();
  return (
    <div className="lang-switch">
      {LANGS.map(([id, name]) => (
        <button key={id} className={lang === id ? "active" : ""} onClick={() => setLang(id)}>
          {name}
        </button>
      ))}
    </div>
  );
}
