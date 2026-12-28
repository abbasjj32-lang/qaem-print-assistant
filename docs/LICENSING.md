# QPA — Licensing and Code Issuance Architecture

## Recommendation
Do **not** create a public or customer-facing offline key-generator application.
The 16-digit code is issued and validated by a private server-side licensing service.
The QPA desktop program is only an activation client.

For the initial manual-sales phase, use a small private web admin console (or a tightly
controlled internal CLI) that calls the same licensing API. Later, qaemsystem.ir checkout
will call that API after payment confirmation. There must be one licensing authority,
not separate manual and automated systems.

## Components

### Desktop activation client
- Creates a random installation/request ID.
- Builds an activation request containing request ID, product/edition, app version,
  and a privacy-reviewed device-binding proof.
- Sends the 16-digit code and request over HTTPS.
- Shows states such as Not activated, Activating, Active, Offline grace, Revoked,
  and Transfer required.
- Stores only a signed entitlement/cache, protected with Windows DPAPI or equivalent.
- Contains only the public verification key; never embeds an admin credential,
  code-generation secret, or signing private key.

### Licensing API
- Validates the licence and device activation request.
- Enforces the device limit (one device for the planned single-device licence).
- Rate-limits attempts and records security/audit events.
- Issues a signed entitlement token containing product, licence ID, device binding,
  activation time, expiry/renewal policy, and permitted features.
- Supports revoke, reissue, transfer, recovery, and support operations.

### Private operator console
- Web-based and accessible only to authorised Qaem operators.
- Strong authentication and MFA.
- After payment confirmation, operator creates a licence, selects edition/term/device
  limit, and receives the one-time 16-digit customer code.
- Supports revoke/replace/extend/transfer with confirmation and audit history.
- Never ships in the QPA installer and never becomes public.

### Customer order flow (phase one)
1. Customer emails **abbasjj@ymail.com** with the activation request shown by QPA.
2. Operator replies with payment instructions.
3. Operator independently confirms payment.
4. Operator issues a single-device licence using the private admin console.
5. The code is emailed to the customer.
6. QPA submits it to the API; the API binds the device and returns a signed entitlement.

Payment addresses are never placed in the public repository. Verify all instructions via
the official email channel.

## Sixteen-digit code security
Generate numeric codes on the server using a cryptographically secure random-number
generator. A 16-digit code has a finite search space and is not sufficient by itself:
combine it with strong online rate limits, one-time redemption rules, device binding,
monitoring, and signed entitlements.

- Avoid sequential codes, timestamps, customer IDs, or predictable serial numbers.
- Store a keyed hash or suitable one-way verification representation, not a plaintext
  list of redeemable codes.
- Display the code to the operator at issuance and do not log it.
- Treat all client-reported hardware attributes as spoofable.
- The server's signing private key belongs in a protected secret store/managed key service.
- The desktop app contains only the public key for signature verification.

The activation response is a signed entitlement, not a local success flag.

## Device binding and transfer
Prefer a locally generated device key protected by the OS, with its public key registered
on the server. Supplementary hardware signals, if used, must be privacy-reviewed,
hashed/normalised, and tolerant of legitimate repairs. Never rely on one brittle raw
hardware serial number. Provide an authenticated transfer path when a PC, motherboard,
drive, or Windows installation is replaced.

## Offline grace
After activation, allow a bounded offline grace period. Set its exact duration before
release. Verify the signed local entitlement and device binding; do not rely on system
time alone. Refresh on reconnect. Licence expiry/revocation must not delete customer
files or templates.

## Why not a separate offline generator?
A generator that signs codes locally exposes its secret if copied or reverse engineered.
A tool that only produces random numbers cannot activate licences authoritatively.
The safer path is:

**Private admin console → Licensing API → Signed entitlement → QPA desktop client**

A private web console is preferable to a separate operator desktop app: it is easier to
secure, audit, update, and connect to qaemsystem.ir. A temporary internal CLI is fine
only if it calls the server and contains no signing secret.

## Future checkout
Authenticate payment webhooks, make order handling idempotent, mark an order paid
server-side before issuing a licence, and prevent retries from issuing duplicates.
Both manual and automated orders must use this same licensing API.
