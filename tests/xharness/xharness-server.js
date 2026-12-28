var ajax_log = null;

function addlog (msg)
{
	if (ajax_log == null)
		ajax_log = document.getElementById ('ajax-log');
	if (ajax_log == null)
		return;
	var newText = msg + "\n" + ajax_log.innerText;
	if (newText.length > 1024)
		newText = newText.substring (0, 1024);
	ajax_log.innerText = newText;
}

function quit ()
{
	var xhttp = new XMLHttpRequest();
	xhttp.onreadystatechange = function() {
		if (this.readyState == 4 && this.status == 200) {
		   window.close ();
		}
	};
	xhttp.open("GET", "/quit", true);
	xhttp.send();
}

function toggleAjaxLogVisibility()
{
	if (ajax_log == null)
		ajax_log = document.getElementById ('ajax-log');
	var button = document.getElementById ('ajax-log-button');
	if (ajax_log.style.display == 'none') {
		ajax_log.style.display = 'block';
		button.innerText = 'Hide log';
	} else {
		ajax_log.style.display = 'none';
		button.innerText = 'Show log';
	}
}

function toggleVisibility (css_class)
{
	var objs = document.getElementsByClassName (css_class);

	for (var i = 0; i < objs.length; i++) {
		var obj = objs [i];

		var pname = 'original-' + css_class + '-display';
		if (obj.hasOwnProperty (pname)) {
			obj.style.display = obj [pname];
			delete obj [pname];
		} else {
			obj [pname] = obj.style.display;
			obj.style.display = 'none';
		}
	}
}

function keyhandler(event)
{
	switch (String.fromCharCode (event.keyCode)) {
	case "q":
	case "Q":
		quit ();
		break;
	}
}

function buildtest(id)
{
	sendrequest ("/build?" + id);
}

function runtest(id)
{
	sendrequest ("/run?" + id);
}

function stoptest(id)
{
	sendrequest ("/stop?" + id);
}

function sendrequest(url, callback)
{
	var xhttp = new XMLHttpRequest();
	xhttp.onreadystatechange = function() {
		if (this.readyState == 4) {
			addlog ("Loaded url: " + url + " with status code: " + this.status + "\nResponse: " + this.responseText);
			if (callback)
				callback (this.responseText);
		}
	};
	xhttp.open("GET", url, true);
	xhttp.send();
	addlog ("Loading url: " + url);
}

function autorefresh()
{
	if (window.location.protocol == "file:") {
		console.log ("Can't autorefresh from file:// urls");
		return;
	}

	var xhttp = new XMLHttpRequest();
	xhttp.onreadystatechange = function() {
		if (this.readyState == 4) {
			addlog ("Reloaded.");
			var parser = new DOMParser ();
			var r = parser.parseFromString (this.responseText, 'text/html');
			var ar_objs = document.getElementsByClassName ("autorefreshable");

			for (var i = 0; i < ar_objs.length; i++) {
				var ar_obj = ar_objs [i];
				if (!ar_obj.id || ar_obj.id.length == 0) {
					console.log ("Found object without id");
					continue;
				}

				var new_obj = r.getElementById (ar_obj.id);
				if (new_obj) {
					if (ar_obj.innerHTML != new_obj.innerHTML)
						ar_obj.innerHTML = new_obj.innerHTML;
					if (ar_obj.style.cssText != new_obj.style.cssText) {
						ar_obj.style = new_obj.style;
					}

					if (ar_obj.classList.contains ('logs'))
						updateLogExpander (ar_obj);
				} else {
					console.log ("Could not find id " + ar_obj.id + " in updated page.");
				}
			}
			setTimeout (autorefresh, 1000);
		}
	};
	xhttp.open("GET", window.location.href, true);
	xhttp.send();
}
