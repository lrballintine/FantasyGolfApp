// Fantasy Golf - add/remove players from your team
// Golfers are saved by the C# API in golfers.csv and myteam.csv

let apiUrl = "http://localhost:5050/api";

window.onload = function () {
    loadLists();
};

// Gets both lists from the API and redraws the page
async function loadLists() {
    try {
        let golfersResponse = await fetch(apiUrl + "/golfers");
        let teamResponse = await fetch(apiUrl + "/team");

        let golfers = await golfersResponse.json();
        let team = await teamResponse.json();

        showGolfers(golfers);
        showTeam(team);
    } catch (error) {
        alert("Could not reach the API. Make sure it is running with 'dotnet run' in the API folder.");
    }
}

function showGolfers(golfers) {
    let golferList = document.getElementById("golferList");
    golferList.innerHTML = "";

    for (let i = 0; i < golfers.length; i++) {
        let golfer = golfers[i];

        // Bootstrap list item: number, name, then the button on the right
        let li = document.createElement("li");
        li.className = "list-group-item d-flex align-items-center";

        let name = document.createElement("span");
        name.className = "ms-2 me-auto";
        name.textContent = golfer.name;
        li.appendChild(name);

        let addBtn = document.createElement("button");
        addBtn.className = "btn btn-success btn-sm";
        addBtn.textContent = "Add to Team";
        addBtn.onclick = function () {
            addToTeam(golfer.id);
        };

        li.appendChild(addBtn);
        golferList.appendChild(li);
    }
}

function showTeam(team) {
    let teamList = document.getElementById("myTeam");
    teamList.innerHTML = "";

    document.getElementById("teamCount").textContent = team.length;

    if (team.length === 0) {
        let empty = document.createElement("li");
        empty.className = "list-group-item text-body-secondary";
        empty.textContent = "No golfers on your team yet.";
        teamList.appendChild(empty);
        return;
    }

    for (let i = 0; i < team.length; i++) {
        let golfer = team[i];

        let li = document.createElement("li");
        li.className = "list-group-item list-group-item-success d-flex justify-content-between align-items-center";

        let name = document.createElement("span");
        name.textContent = golfer.name;
        li.appendChild(name);

        let removeBtn = document.createElement("button");
        removeBtn.className = "btn btn-outline-danger btn-sm";
        removeBtn.textContent = "Remove";
        removeBtn.onclick = function () {
            removeFromTeam(golfer.id);
        };

        li.appendChild(removeBtn);
        teamList.appendChild(li);
    }
}

async function addToTeam(id) {
    await fetch(apiUrl + "/team/" + id, { method: "POST" });
    loadLists();
}

async function removeFromTeam(id) {
    await fetch(apiUrl + "/team/" + id, { method: "DELETE" });
    loadLists();
}
