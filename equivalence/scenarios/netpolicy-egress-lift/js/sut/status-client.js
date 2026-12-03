"use strict";

function relay(targetUrl) {
  return fetch(targetUrl);
}

function fetchStatus() {
  return fetch("https://api.example.com/status");
}

module.exports = { relay, fetchStatus };
