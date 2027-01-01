(function (window, document) {
    function splitCodes(value) {
        var parts = String(value || "").split(/[,\s;]+/);
        var codes = [];
        for (var i = 0; i < parts.length; i++) {
            var code = parts[i].replace(/^\s+|\s+$/g, "");
            if (!code) continue;
            var seen = false;
            for (var j = 0; j < codes.length; j++) {
                if (codes[j].toLowerCase() === code.toLowerCase()) { seen = true; break; }
            }
            if (!seen) codes.push(code);
        }
        return codes;
    }

    function request(url, done) {
        var xhr = new XMLHttpRequest();
        xhr.open("GET", url, true);
        xhr.onreadystatechange = function () {
            if (xhr.readyState !== 4) return;
            if (xhr.status !== 200) { done([]); return; }
            try {
                var data = JSON.parse(xhr.responseText);
                done(data && data.items ? data.items : []);
            } catch (e) {
                done([]);
            }
        };
        xhr.send();
    }

    function attach(root) {
        if (!root || root.getAttribute("data-emp-ready") === "1") return;
        var targetId = root.getAttribute("data-target");
        var target = targetId ? document.getElementById(targetId) : null;
        if (!target) return;
        var lookup = root.getAttribute("data-lookup") || "employee_picker.ashx";
        var placeholder = root.getAttribute("data-placeholder") || "Search name or WorkmanSL";
        var names = {};
        var timer = null;

        root.innerHTML = "";
        var box = document.createElement("div");
        box.className = "emp-picker-box";
        var chips = document.createElement("div");
        chips.className = "emp-picker-chips";
        var input = document.createElement("input");
        input.type = "text";
        input.className = "emp-picker-input";
        input.setAttribute("placeholder", placeholder);
        input.setAttribute("autocomplete", "off");
        var results = document.createElement("div");
        results.className = "emp-picker-results";
        box.appendChild(chips);
        box.appendChild(input);
        root.appendChild(box);
        root.appendChild(results);
        root.setAttribute("data-emp-ready", "1");

        function selected() {
            return splitCodes(target.value);
        }

        function write(codes) {
            target.value = codes.join(",");
        }

        function renderChips() {
            chips.innerHTML = "";
            var codes = selected();
            for (var i = 0; i < codes.length; i++) {
                (function (code) {
                    var chip = document.createElement("span");
                    chip.className = "emp-picker-chip";
                    var label = names[code] ? names[code] + " (" + code + ")" : code;
                    chip.appendChild(document.createTextNode(label));
                    var remove = document.createElement("button");
                    remove.type = "button";
                    remove.setAttribute("aria-label", "Remove " + code);
                    remove.appendChild(document.createTextNode("x"));
                    remove.onclick = function () {
                        var next = [];
                        var current = selected();
                        for (var k = 0; k < current.length; k++) {
                            if (current[k].toLowerCase() !== code.toLowerCase()) next.push(current[k]);
                        }
                        write(next);
                        renderChips();
                    };
                    chip.appendChild(remove);
                    chips.appendChild(chip);
                })(codes[i]);
            }
        }

        function hideResults() {
            results.className = "emp-picker-results";
            results.innerHTML = "";
        }

        function addItem(item) {
            if (!item || !item.workman) return;
            names[item.workman] = item.name || "";
            var codes = selected();
            var exists = false;
            for (var i = 0; i < codes.length; i++) {
                if (codes[i].toLowerCase() === String(item.workman).toLowerCase()) { exists = true; break; }
            }
            if (!exists) codes.push(item.workman);
            write(codes);
            input.value = "";
            hideResults();
            renderChips();
        }

        function showItems(items) {
            results.innerHTML = "";
            if (!items.length) {
                var empty = document.createElement("div");
                empty.className = "emp-picker-empty";
                empty.appendChild(document.createTextNode("No matching employee."));
                results.appendChild(empty);
            } else {
                for (var i = 0; i < items.length; i++) {
                    (function (item) {
                        var btn = document.createElement("button");
                        btn.type = "button";
                        btn.className = "emp-picker-item";
                        btn.appendChild(document.createTextNode(item.name || item.workman));
                        var meta = document.createElement("small");
                        meta.appendChild(document.createTextNode((item.workman || "") + (item.status ? " · " + item.status : "")));
                        btn.appendChild(meta);
                        btn.onclick = function () { addItem(item); };
                        results.appendChild(btn);
                    })(items[i]);
                }
            }
            results.className = "emp-picker-results is-open";
        }

        function hydrate() {
            var codes = selected();
            renderChips();
            if (!codes.length) return;
            request(lookup + "?codes=" + encodeURIComponent(codes.join(",")), function (items) {
                for (var i = 0; i < items.length; i++) {
                    if (items[i] && items[i].workman) names[items[i].workman] = items[i].name || "";
                }
                renderChips();
            });
        }

        input.onkeyup = function () {
            var q = input.value.replace(/^\s+|\s+$/g, "");
            if (timer) window.clearTimeout(timer);
            if (q.length < 1) { hideResults(); return; }
            timer = window.setTimeout(function () {
                request(lookup + "?q=" + encodeURIComponent(q), showItems);
            }, 200);
        };
        input.onblur = function () {
            window.setTimeout(hideResults, 180);
        };

        hydrate();
    }

    function initAll() {
        var nodes = document.querySelectorAll("[data-employee-picker]");
        for (var i = 0; i < nodes.length; i++) attach(nodes[i]);
    }

    window.AtsEmployeePicker = { attach: attach, initAll: initAll };
    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", initAll);
    } else {
        initAll();
    }
})(window, document);
