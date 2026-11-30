import { requestApi } from "./request.js";

export async function getHealth() {
  return requestApi("/api/health");
}

export async function getLocalization(language) {
  const query = new URLSearchParams({ language });
  const response = await requestApi(`/api/localization?${query}`);
  const localization = await response.json();
  if (!localization || typeof localization !== "object"
      || typeof localization.language !== "string"
      || Object.values(localization).some(value => typeof value !== "string")) {
    throw new Error("The server returned an unexpected localization response.");
  }

  return localization;
}

export async function getLanguages() {
  const response = await requestApi("/api/languages");
  const languages = await response.json();
  if (!Array.isArray(languages)
      || languages.some(language => !language
        || typeof language.code !== "string"
        || typeof language.name !== "string")) {
    throw new Error("The server returned an unexpected supported languages response.");
  }

  return languages;
}
