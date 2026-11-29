const statusMessage = document.querySelector("#app-status");

export function setStatus(message) {
  statusMessage.textContent = message;
}

export function roomErrorMessage(error, telegram, localization) {
  if (error.status === 401) {
    return telegram?.initData
      ? localization.statusInvalidTelegram
      : localization.statusOpenInTelegram;
  }
  if (error.status === 404) {
    return localization.statusRoomNotFound;
  }
  if (error.status === 503) {
    return localization.statusServerNotConfigured;
  }
  if (error instanceof TypeError) {
    return localization.statusConnectionError;
  }
  return localization.statusRoomError;
}

export function roomsErrorMessage(error, telegram, localization) {
  if (error.status === 401) {
    return telegram?.initData
      ? localization.statusInvalidTelegram
      : localization.statusOpenInTelegram;
  }
  if (error.status === 503) {
    return localization.statusServerNotConfigured;
  }
  if (error instanceof TypeError) {
    return localization.statusConnectionError;
  }
  return localization.statusRoomsError;
}

export function wishErrorMessage(error, localization) {
  if (error.status === 401) {
    return localization.statusInvalidTelegram;
  }
  if (error instanceof TypeError) {
    return localization.statusConnectionError;
  }
  return localization.statusWishError;
}
