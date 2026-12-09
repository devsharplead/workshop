# رابط چت Customer Order Agent

یک صفحه چت فارسی و راست‌چین با Angular Standalone و Tailwind CSS v4 که به Minimal API پروژه OrderAgent متصل می‌شود.

## پیش‌نیازها

- Node.js سازگار با Angular 21 (Node.js 20.19+، 22.12+ یا 24)
- npm
- بک‌اند ASP.NET Core که endpoint زیر را ارائه می‌کند:
  - `POST /api/chat`

## راه‌اندازی

```bash
npm install
npm start
```

رابط کاربری به‌صورت پیش‌فرض روی `http://localhost:4200` اجرا می‌شود.

## اتصال به Backend

فایل `proxy.conf.json` به‌صورت پیش‌فرض درخواست‌های `/api` را به این آدرس می‌فرستد:

```json
{
  "/api": {
    "target": "http://localhost:5000",
    "secure": false,
    "changeOrigin": true,
    "logLevel": "debug"
  }
}
```

برای هماهنگی با نمونه Minimal API، بک‌اند را با این دستور روی پورت 5000 اجرا کن:

```bash
dotnet run --urls http://localhost:5000
```

اگر بک‌اند روی پورت دیگری اجرا می‌شود، مقدار `target` در `proxy.conf.json` را تغییر بده. چون درخواست از طریق Angular dev-server proxy عبور می‌کند، در حالت توسعه نیازی به فعال‌کردن CORS نیست.

## قرارداد API

درخواست:

```json
{
  "sessionId": "optional-session-id",
  "message": "چه لپ‌تاپ‌هایی موجود دارید؟"
}
```

پاسخ:

```json
{
  "sessionId": "server-session-id",
  "reply": "دو مدل لپ‌تاپ موجود داریم..."
}
```

این قرارداد با Minimal API نمونه پروژه OrderAgent هماهنگ است.

## رفتار صفحه

- گفت‌وگوی فارسی و راست‌چین
- ارسال پیام با Enter و خط جدید با Shift+Enter
- نمایش وضعیت در حال پاسخ‌گویی
- نمایش خطا در صورت قطع ارتباط با Backend
- نگهداری `sessionId` و تاریخچه نمایشی در `sessionStorage` مرورگر
- دکمه شروع گفت‌وگوی جدید برای ایجاد Session جدید

> این حافظه فقط در همان تب مرورگر نگهداری می‌شود. حافظه اصلی مکالمه سمت سرور و داخل `AgentSession` قرار دارد و با Restart سرور از بین می‌رود.

## Build

```bash
npm run build
```

فایل‌های خروجی در پوشه `dist/` تولید می‌شوند.
