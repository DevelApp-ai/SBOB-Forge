"use strict";

function fetchStatus() {
  return fetch("https://Bücher.Example/status");
}

module.exports = { fetchStatus };
