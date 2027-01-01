// Shared by all the pages after the login: the menu, the calls to the API, and small helpers.

const params = new URLSearchParams(location.search); // team.html?projectId=5
const user = JSON.parse(sessionStorage.getItem("user")); // saved by index.html

if (!user) location.href = "index.html";

const isStudent = user.role === "Student";
const isCoordinator = user.role === "Coordinator";
const isEmployer = user.permissions.includes("employ");
const isMentor = user.permissions.includes("mentor");
const isAdmin = user.permissions.includes("register-members");
const canManageSkills = user.permissions.includes("manage-skills");

// ----- The menu: every role sees its own pages -----

document.querySelector("header").innerHTML = `
  <b>SkillBridge</b>
  <nav>
    ${isStudent ? `
      <a href="projects.html">Projects</a>
      <a href="applications.html">My applications</a>
      <a href="teams.html">My teams</a>
      <a href="tasks.html">My tasks</a>
      <a href="portfolio.html">Portfolio</a>
      <a href="profile.html">Profile</a>` : ""}
    ${isEmployer ? `<a href="my-projects.html">My projects</a>` : ""}
    ${isMentor ? `
      <a href="teams.html">My teams</a>
      <a href="reviews.html">Work to review</a>` : ""}
    ${isCoordinator ? `
      <a href="dashboard.html">Dashboard</a>
      <a href="requests.html">Project requests</a>
      <a href="student-applications.html">Applications</a>` : ""}
    ${canManageSkills ? `<a href="skills.html">Skills</a>` : ""}
    ${isAdmin ? `<a href="register.html">New account</a>` : ""}
    <a href="notifications.html">Notifications</a>
  </nav>
  <span>${esc(user.fullName)}</span>
  <a href="index.html" onclick="sessionStorage.clear()">Log out</a>`;

document.querySelector("header").insertAdjacentHTML("afterend", `<p id="message"></p>`);

// ----- Calling the API -----

/** Example: await api("/api/projects/5/team/join", "POST") */
async function api(url, method = "GET", data) {
  if (method !== "GET") showMessage(""); // hide the message of the last action

  const isForm = data instanceof FormData; // only when a file is uploaded
  const headers = { Authorization: "Bearer " + user.token };
  if (data && !isForm) headers["Content-Type"] = "application/json";

  const response = await fetch(url, { method, headers, body: isForm ? data : JSON.stringify(data) });

  if (response.status === 401) location.href = "index.html"; // the login ended
  if (response.status === 403) throw new Error("You do not have permission to do this.");
  if (!response.ok) {
    const problem = await response.json();
    throw new Error(problem.errors ? Object.values(problem.errors).flat().join(" ") : problem.detail);
  }
  return response.json();
}

// Any error that the API returns is shown at the top of the page.
window.addEventListener("unhandledrejection", event => showMessage(event.reason.message));

function showMessage(text) {
  document.getElementById("message").textContent = text;
}

// ----- Forms -----

/** Reads the fields of a form as an object, with the button that was clicked. An empty field becomes null. */
function readForm(event) {
  event.preventDefault(); // the browser must not send the form itself
  const form = new FormData(event.target, event.submitter);
  const data = Object.fromEntries(form);
  for (const name in data) {
    if (data[name] === "") data[name] = null;
  }
  data.skillIds = form.getAll("skillIds").map(Number); // all the checked skills, as ids
  return data;
}

function fillForm(form, data) {
  for (const name in data) {
    if (form.elements[name]) form.elements[name].value = data[name];
  }
}

function skillBoxes(skills, selected = []) {
  return skills.map(skill => `
    <label class="check">
      <input type="checkbox" name="skillIds" value="${skill.id}" ${selected.some(item => item.id === skill.id) ? "checked" : ""}>
      ${esc(skill.name)}
    </label>`).join("");
}

// ----- Showing data -----

function show(id, html) {
  document.getElementById(id).innerHTML = html;
}

function showRows(id, items, toRow) {
  show(id, items.map(toRow).join("") || `<tr><td colspan="9">Nothing to show.</td></tr>`);
}

/** Every text from the API goes through esc, so a user cannot add HTML to the page. */
function esc(text) {
  return String(text ?? "").replace(/[&<>"]/g, letter => `&#${letter.charCodeAt(0)};`);
}

/** "PendingReview" becomes "Pending Review" */
function words(status) {
  return status.replace(/([a-z])([A-Z])/g, "$1 $2");
}

/** The API sends UTC time. This shows it in the local time: 2027-01-15 14:30 */
function time(value) {
  return new Date(value.endsWith("Z") ? value : value + "Z").toLocaleString("sv-SE", { dateStyle: "short", timeStyle: "short" });
}

function names(skills) {
  return esc(skills.map(skill => skill.name).join(", ")) || "-";
}

// ----- The links and files of a submission -----

function workLinks(items) {
  return items.map(item => item.type === "Link"
    ? `<a href="${esc(item.url)}" target="_blank">${esc(item.url)}</a>`
    : `<a href="${esc(item.url)}" onclick="downloadFile(event)">${esc(item.fileName)}</a>`).join("<br>");
}

/** A normal link cannot send the token, so the file is read with fetch and then saved. */
async function downloadFile(event) {
  event.preventDefault();
  const response = await fetch(event.target.href, { headers: { Authorization: "Bearer " + user.token } });
  if (!response.ok) throw new Error("The file was not found.");

  const link = document.createElement("a");
  link.href = URL.createObjectURL(await response.blob());
  link.download = event.target.textContent;
  link.click();
}
