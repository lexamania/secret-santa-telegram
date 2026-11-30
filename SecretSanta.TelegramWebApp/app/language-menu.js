import { updateLanguage } from "../api/user.js";
import { setStatus } from "./status.js";

export function initializeLanguageMenu(telegram, localization, languages) {
  const menu = document.querySelector(".language-menu");
  const container = menu.querySelector(".language-options");
  const options = languages.map(language => {
    const option = document.createElement("button");
    option.type = "button";
    option.dataset.language = language.code;
    option.textContent = language.name;
    container.append(option);
    return option;
  });

  for (const option of options) {
    option.setAttribute(
      "aria-current",
      option.dataset.language === localization.language ? "true" : "false",
    );
    option.addEventListener("click", async () => {
      if (option.dataset.language === localization.language) {
        menu.open = false;
        return;
      }

      for (const languageOption of options) {
        languageOption.disabled = true;
      }

      try {
        await updateLanguage(telegram?.initData, option.dataset.language);
        if (!telegram?.initData) {
          localStorage.setItem("secret-santa-language", option.dataset.language);
        }
        location.reload();
      } catch {
        setStatus(localization.statusLanguageUpdateError);
        for (const languageOption of options) {
          languageOption.disabled = false;
        }
      }
    });
  }
}
