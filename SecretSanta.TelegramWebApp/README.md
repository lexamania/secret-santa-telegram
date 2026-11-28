# Secret Santa Telegram Mini App

The Mini App frontend is built with plain HTML, CSS, and JavaScript. It has no
build step or package dependencies. It lists rooms and shows room information
and participants from the ASP.NET Core API; room creation and other actions
are not implemented yet.

## Frontend files

- `app.js` starts the app and coordinates page state.
- `telegram.js` initializes the Telegram Mini App SDK and applies Telegram
  theme colors.
- `api.js` contains shared API request helpers and error handling.
- `rooms.js` renders the room list and links each room to its details page.
- `room-details.js` renders room information and its participants.

Add feature-specific modules (for example `wishes.js`) when those screens and
API operations are implemented.

## Run locally with .NET

Set the same bot token used by the Telegram bot so the API can validate Mini
App sessions:

```sh
export TelegramBot__Token="your-bot-token"
```

From the repository root, start the ASP.NET Core host:

```sh
dotnet run --project SecretSanta.TelegramApi
```

Then open `http://localhost:5080`. In the Development environment, the page
loads sample rooms so its layout can be previewed in a regular browser without
Telegram. Other environments require a valid Telegram session and display a
preview notice when opened outside Telegram. The API project serves these
frontend files from its `wwwroot` path, including when published. Telegram
Mini Apps must be served from a public HTTPS URL when registered for use in
Telegram.

## Telegram integration

The page loads Telegram's official `telegram-web-app.js` SDK and uses it for
`ready()`, `expand()`, theme colors, and the signed `initData` needed by the
rooms endpoint. It does not display unverified user identity. The rooms
endpoints accept Telegram `initData` in the `X-Telegram-Init-Data` header and
validate it on the server before returning the current user's rooms or room
details. Room details are available only to participants and include their
in-room names without Telegram user identifiers or private wish/target data.
The local API
defaults to the same LiteDB file as the bot; set `LiteDb__DatabasePath` to
override it.

Mini App text is stored in `SecretSanta.Localization/Resources/WebAppContent.resx`
and loaded from `/api/localization`. Ukrainian is the current supported and
default language; the API falls back to it when the requested language is not
supported.
