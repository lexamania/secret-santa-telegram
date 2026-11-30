# Secret Santa Telegram Mini App

The Mini App frontend is built with plain HTML, CSS, and JavaScript. It has no
build step or package dependencies. It lists rooms, lets admins remove rooms
from the list and edit rooms or start the draw from each room's admin panel,
shows room information and participants, and lets each participant manage
their own wishes.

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
- `api/rooms.js` contains room listing/creation, room edit/removal, and
  room-details requests. The details response also includes the current user's
  information and assigned recipient when available.
- `api/user.js` contains wish management and image retrieval requests.
- `api/common.js` contains localization and health-check requests.
- `api/request.js` contains shared request handling and API errors.
- `app/rooms.js` renders the room list and links each room to its details page.
- `app/room-details.js` renders room information, profiles, wishes, and
  participants. `app/room-admin.js` loads the admin-panel fragment and handles
  editing and draw actions.
- `views/rooms.html` and `views/room-details.html` contain the page-specific
  content inserted into the shared shell.
- `views/profile-card.html` contains the shared template used for both the
  current participant and their assigned gift recipient.
- `views/room-admin-panel.html` contains the room admin panel, loaded separately
  into the room details view.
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
The local API defaults to the same LiteDB file as the bot; set
`LiteDb__DatabasePath` to override it. Starting a draw assigns a different
participant to every user and sends each participant their recipient and
available text wishes through Telegram. Development sample rooms are read-only
previews; wish changes and admin room management require an authenticated
Telegram session.

Mini App text is stored in `SecretSanta.Localization/Resources/WebAppContent.resx`
and its culture-specific resource files, then loaded from `/api/localization`.
The supported languages and their native names are loaded from `/api/languages`.
Ukrainian is the default language; Ukrainian, English, and russian are currently
available. The selection is saved to the user's profile and used the next time
the Mini App loads. In Development, the test API keeps the selected language
in memory until the API restarts; a browser preview without Telegram also keeps
the selection in local storage.
