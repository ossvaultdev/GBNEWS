"use strict";
// The assistants (windows with steps) and the works of the AI models.
document.addEventListener("DOMContentLoaded", () => {
  document.querySelectorAll("dialog[data-wizard]").forEach(dialog => {
    const steps = [...dialog.querySelectorAll("[data-step]")];
    const marks = [...dialog.querySelectorAll(".wizard-steps li")];
    const button = name => dialog.querySelector(`[data-${name}]`);
    let place = 0;
    const show = next => {
      place = Math.min(Math.max(next, 0), steps.length - 1);
      steps.forEach((step, index) => { step.hidden = index !== place; });
      marks.forEach((mark, index) => {
        mark.classList.toggle("selected", index === place);
        if (index === place) mark.setAttribute("aria-current", "step"); else mark.removeAttribute("aria-current");
      });
      button("back").hidden = place === 0;
      button("next").hidden = place === steps.length - 1;
      dialog.querySelectorAll("[data-finish]").forEach(item => { item.hidden = place !== steps.length - 1; });
    };
    const valid = step => [...step.querySelectorAll("input, select, textarea")]
      .every(input => input.disabled || input.closest("[hidden]") || input.reportValidity());
    // The choice of the models: at least one must be ticked.
    const chosen = step => {
      const warning = step.querySelector("[data-choice-warning]");
      if (!warning) return true;
      warning.hidden = step.querySelector("input:checked") !== null;
      return warning.hidden;
    };
    button("back").addEventListener("click", () => show(place - 1));
    button("next").addEventListener("click", () => { if (valid(steps[place]) && chosen(steps[place])) show(place + 1); });
    // Enter goes to the next step; the last one sends the form.
    dialog.querySelector("form").addEventListener("submit", event => {
      if (place < steps.length - 1) { event.preventDefault(); button("next").click(); }
    });
    dialog.addEventListener("prepare", event => {
      dialog.querySelectorAll("[data-choice-warning]").forEach(item => { item.hidden = true; });
      show(0);
      prepare(dialog, event.detail);
    });
    show(0);
  });

  const option = (key, name, details) => {
    const label = document.createElement("label");
    const input = Object.assign(document.createElement("input"), { type: "checkbox", name: "models", value: key });
    const text = document.createElement("span");
    const strong = document.createElement("strong");
    const small = document.createElement("small");
    strong.textContent = name;
    small.textContent = details;
    text.append(strong, " ", small);
    label.append(input, " ", text);
    return label;
  };

  const engines = new Map();
  const readEngines = address => {
    if (!engines.has(address)) engines.set(address, fetch(address).then(answer => answer.ok ? answer.json() : Promise.reject(answer.status)));
    return engines.get(address);
  };

  async function prepare(dialog, values) {
    const checks = dialog.querySelector("[data-field-checks]");
    if (checks) {
      checks.replaceChildren(...values.fields.map(name => {
        const label = document.createElement("label");
        const input = Object.assign(document.createElement("input"), { type: "checkbox", name: "modelFields", value: name, checked: name === values.field });
        label.append(input, " " + name);
        return label;
      }));
    }
    updateInstruction(dialog);
    const list = dialog.querySelector("[data-engine-list]");
    if (!list || list.dataset.ready) return;
    const state = list.querySelector("[data-engine-state]");
    try {
      const answer = await readEngines(dialog.dataset.engines);
      if (list.dataset.ready) return;
      list.dataset.ready = "true";
      answer.ollamaModels.forEach(name => list.append(option("ollama:" + name, name, "Ollama")));
      answer.serverModels.forEach(name => list.append(option("server:" + name, name, answer.server)));
      state.textContent = answer.ollama === "running"
        ? (answer.ollamaModels.length + answer.serverModels.length ? "" : state.dataset.empty)
        : state.dataset[answer.ollama];
      if (answer.problem) state.textContent += " " + answer.problem;
    } catch {
      state.textContent = state.dataset.failed;
    }
  }

  // The instruction only serves the language models.
  const updateInstruction = dialog => {
    const part = dialog.querySelector("[data-needs-instruction]");
    if (!part) return;
    const used = [...dialog.querySelectorAll('input[name="models"]:checked')].some(input => !input.value.startsWith("own:"));
    part.hidden = !used;
    part.querySelector("textarea").required = used;
  };
  document.querySelectorAll("dialog[data-wizard]").forEach(dialog => dialog.addEventListener("change", event => {
    if (event.target.name === "models") updateInstruction(dialog);
  }));

  document.querySelectorAll("[data-preset]").forEach(select => select.addEventListener("change", () => {
    const form = select.form;
    const fields = [...form.querySelectorAll('input[name="modelFields"]:checked')].map(input => `{${input.value}}`);
    if (select.value) form.elements.instruction.value = select.value.replace("{0}", fields.join(" ") || "…");
  }));

  // The fields of a table chosen in a list.
  const tables = JSON.parse(document.getElementById("table-fields")?.textContent ?? "{}");
  document.querySelectorAll("[data-table-choice]").forEach(select => {
    const fill = () => select.form.querySelectorAll("[data-table-field]").forEach(list => {
      const names = tables[select.value] ?? [];
      const chosen = list.value;
      list.replaceChildren(...names.map(name => new Option(name, name)));
      if (names.includes(chosen)) list.value = chosen;
      else if (list.dataset.tableField === "last" && names.length) list.value = names[names.length - 1];
    });
    select.addEventListener("change", fill);
    fill();
  });

  // The names of the language models in a list.
  document.querySelectorAll("select[data-engine-choice]").forEach(async select => {
    try {
      const answer = await readEngines(select.dataset.engineChoice);
      const names = [...answer.ollamaModels.map(name => ["", name]), ...answer.serverModels.map(name => ["server:", name])];
      if (names.length) select.replaceChildren(...names.map(([start, name]) => new Option(name, start + name)));
    } catch { /* The list keeps its message. */ }
  });
  document.querySelectorAll("[data-ollama]").forEach(async panel => {
    let state = "stopped";
    let answer = null;
    try { answer = await readEngines(panel.dataset.ollama); state = answer.ollama; } catch { /* It stays "stopped". */ }
    panel.querySelectorAll("[data-state]").forEach(item => { item.hidden = item.dataset.state !== state; });
    panel.querySelectorAll("[data-ollama-models]").forEach(item => { item.textContent = answer?.ollamaModels.join(", ") || "–"; });
    panel.querySelectorAll("[data-server-models]").forEach(item => { item.textContent = answer?.problem || answer?.serverModels.join(", ") || "–"; });
  });

  // Follows the work, then shows its result.
  const job = document.querySelector("[data-job]");
  if (job?.dataset.job) {
    const follow = async () => {
      try {
        const answer = await fetch(job.dataset.job);
        const state = answer.ok ? await answer.json() : null;
        if (state?.state === "running") {
          job.querySelector("[data-job-step]").textContent = state.step;
          job.querySelector("progress").value = state.progress;
        } else if (!document.querySelector("dialog[open]")) {
          location.replace(location.href);
          return;
        }
      } catch { /* The next try can work. */ }
      setTimeout(follow, 1000);
    };
    setTimeout(follow, 700);
  }
});
