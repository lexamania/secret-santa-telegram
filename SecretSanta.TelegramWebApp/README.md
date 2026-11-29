# Secret Santa Telegram Mini App

The Mini App frontend is built with plain HTML, CSS, and JavaScript. It has no
build step or package dependencies. It lists rooms, shows room information and
participants, and lets each participant manage their own wishes.

## Frontend files

- `app.js` is the entry point. `app/start.js` loads localization
  and dispatches to the requested page.
- `app/rooms-page.js` loads and renders the room list.
- `app/room-page.js` loads and renders one room.
- `app/room-wishes.js` handles wish submission and removal in the room page.
- `app/localization.js` applies localized strings to the document.
- `app/status.js` centralizes status messages and API error mapping.
- `app/views.js` loads the selected page fragment into the HTML shell.
- `app/telegram.js` initializes the Telegram Mini App SDK and applies Telegram
  theme colors.
- `api/rooms.js` contains room list and room-details requests. The
  details response also includes the current user's information and assigned
  recipient when available.
- `api/user.js` contains wish management and image retrieval requests.
- `api/common.js` contains localization and health-check requests.
- `api/request.js` contains shared request handling and API errors.
- `app/rooms.js` renders the room list and links each room to its details page.
- `app/room-details.js` loads the reusable profile-card template and renders room
  information, profiles, wishes, and participants.
- `views/rooms.html` and `views/room-details.html` contain the page-specific
  content inserted into the shared shell.
- `views/profile-card.html` contains the shared template used for both the
  current participant and their assigned gift recipient.
- `styles/base.css` contains shared tokens, shell, typography, and common UI.
- `styles/rooms.css`, `styles/room-details.css`, and
  `styles/profile-card.css` contain styles scoped to their respective views.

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
details. Room details are available only to participants and include the
current participant's profile and wishes, without Telegram user identifiers or
other participants' private wish/target data. Wishes can contain text and an
image. Uploaded images are sent to the user's Telegram chat so the Bot API can
return a Telegram `file_id`; only that ID is stored with the wish. The API
retrieves the image from Telegram when displaying the wish.
The local API
defaults to the same LiteDB file as the bot; set `LiteDb__DatabasePath` to
override it. Development sample rooms are read-only previews; wish changes
require an authenticated Telegram session.

Mini App text is stored in `SecretSanta.Localization/Resources/WebAppContent.resx`
and loaded from `/api/localization`. Ukrainian is the current supported and
default language; the API falls back to it when the requested language is not
supported.
