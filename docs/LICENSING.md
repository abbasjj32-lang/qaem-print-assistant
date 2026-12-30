# QPA — Serverless-first licensing and updates

## Decision

QPA must be commercially distributable before Qaem has dedicated servers, a hosted database,
or an online licensing service. The first commercial release therefore uses **offline,
digitally signed license files**. Public GitHub Releases can host installers and release
metadata; GitHub is not used as a customer-license database.

This is a deliberate first phase, not a dead end. A future licensing API can be added
without changing the print, image-processing, or document-layout engines.

## Phase 1 — offline activation (no server)

### Customer workflow

1. The customer opens **License / Activation** in QPA.
2. QPA creates a local device key pair. The private key is protected by Windows DPAPI
   and never leaves the customer's PC.
3. QPA exports a small activation-request file containing product ID, app version,
   a random request ID, and the device public-key fingerprint. It must not expose raw
   hardware serial numbers.
4. The customer sends that file to the publisher through the agreed sales/support channel.
5. The publisher confirms payment manually and uses a separate private issuer utility
   to sign a license file for that device.
6. The customer imports the signed license file. QPA validates the signature using its
   embedded public key and checks the device-key fingerprint.
7. QPA stores the entitlement locally, protected with DPAPI.

No internet connection is required for activation or normal use after the license file
has been issued.

### Cryptographic design

- Use ECDSA P-256 with SHA-256 (or another reviewed asymmetric signature scheme).
- The desktop app contains **only the public verification key**.
- The private signing key exists only in the publisher's offline issuer environment.
- The private key must never be committed, uploaded to GitHub, included in Actions
  artifacts, copied into the installer, or sent to customers.
- Sign a canonical, versioned payload containing:
  - schema version and product identifier;
  - unique license ID and edition;
  - issue date and optional expiry date;
  - device public-key fingerprint;
  - permitted feature identifiers;
  - optional customer/order reference that does not reveal sensitive payment data.
- Reject unknown product IDs, malformed payloads, invalid signatures, and mismatched
  device fingerprints.
- Keep license parsing strict and versioned. Do not treat a local Boolean flag or an
  unsigned JSON file as an activation.

### Publisher issuer utility

A separate publisher-only command-line utility should:
- create the signing key pair on the publisher's own trusted computer;
- export the public key for embedding in the app;
- keep the private key encrypted/protected by the operating system and backed up offline;
- read a customer activation request and issue a signed license file;
- support perpetual and time-limited licenses, editions, and feature entitlements;
- validate inputs and show a confirmation summary before signing;
- never log or retain unnecessary customer data.

The issuer utility may be built from source in this repository, but the private key file
must remain outside the repository and outside all automated build pipelines. Do not
publish a production issuer binary or generate a production key until the publisher has
chosen and secured the key-storage and backup location.

### Device changes and transfers

Offline licensing cannot provide immediate central revocation or enforce a live global
device limit. A signed license can be bound to one device key, and a transfer can be
handled manually by issuing a replacement for a new activation request. The publisher
must document how many transfers are included and how recovery is handled after Windows
reinstallation, motherboard replacement, or loss of the local DPAPI key.

Do not bind licenses to a single raw disk serial or other brittle hardware identifier.
A device key protected by Windows is more privacy-preserving and tolerant of hardware
repairs, but a Windows profile/OS reset may require a manual transfer.

### Trial policy

A trial may be offered without a server, but its anti-tamper guarantees are weaker than
online licensing. Local clock rollback, system restore, or reinstall can undermine a
purely offline time limit. If a 14-day trial is used, store its state with DPAPI and
detect obvious clock rollback; describe it as a reasonable deterrent, not an unbreakable
security boundary. Do not block access to customer-created files when a trial expires.

## Phase 2 — updates through public GitHub Releases

- Use the repository's public GitHub Releases API as the update feed.
- Stable builds check only the latest stable release. Preview builds may opt into
  prereleases through an explicit user setting.
- Network errors must never block startup, printing, or offline work.
- Show the version, release notes, and a clear Download action.
- Do not silently install updates. The user chooses when to download and run the installer.
- Verify SHA-256 checksums before offering a downloaded installer for launch.
- Do not embed GitHub tokens, private credentials, or signing secrets in QPA.
- Never advertise a preview build as stable.

## Phase 3 — optional online service

When sales volume justifies hosting, add a licensing API for:
- online redemption and one-time 16-digit activation codes;
- central device counts and authenticated transfers;
- revocation, reissue, renewals, and audit history;
- payment integration and customer self-service.

The API should issue the same signed entitlement format that QPA already validates.
That keeps the desktop verification layer stable and avoids a rewrite.

## Commercial release checklist

- [ ] Publisher-generated signing key pair; private key stored and backed up offline.
- [ ] Public verification key embedded in QPA.
- [ ] Publisher-only issuer utility and documented issuance procedure.
- [ ] Activation request export and signed-license import in QPA.
- [ ] DPAPI-protected device key and entitlement storage.
- [ ] Tests for valid, expired, altered, wrong-product, and wrong-device licenses.
- [ ] Manual transfer/recovery procedure.
- [ ] Trial policy and customer-facing wording approved.
- [ ] GitHub update check, stable/preview separation, checksum verification.
- [ ] EULA and privacy notice reviewed before sale.
- [ ] Windows code-signing certificate considered for installer and executable reputation.

## Important limitations

Offline licensing cannot instantly revoke a license or maintain a globally authoritative
device count. GitHub Releases is suitable for public application distribution, not private
customer records. Code signing and license signing are different: a signed license does
not make an unsigned Windows installer trusted by SmartScreen.
