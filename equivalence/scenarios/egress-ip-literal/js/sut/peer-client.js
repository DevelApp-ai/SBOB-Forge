"use strict";

function fetchPeerStatus() {
  return fetch("http://203.0.113.10:8080/status");
}

module.exports = { fetchPeerStatus };
