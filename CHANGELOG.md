# Changelog

## [0.52.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.51.0...v0.52.0) (2026-12-28)


### ⚠ BREAKING CHANGES

* **api:** templates take and return STL documents and list their versions

### Features

* **api:** sync OpenAPI spec from production ([f1a0037](https://github.com/sentdm/sent-dm-csharp/commit/f1a00373fa2fbb595409675909cbcd327500aff0))
* **api:** templates take and return STL documents and list their versions ([fc28bdc](https://github.com/sentdm/sent-dm-csharp/commit/fc28bdc5d83a844d18b7c245ccfa4ed4fd07cda0))

## [0.51.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.50.0...v0.51.0) (2026-12-25)


### Features

* **api:** messages return scheduled_at and take agent_id, and numbers return sender_id ([6dbad48](https://github.com/sentdm/sent-dm-csharp/commit/6dbad48c25019cf015cc15baa6855e74d3307108))

## [0.50.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.49.0...v0.50.0) (2026-12-11)


### Features

* **api:** sync OpenAPI spec from production ([ea77d03](https://github.com/sentdm/sent-dm-csharp/commit/ea77d030d6c1e1bcf2f46005a6eb98f6c317318d))
* **api:** sync OpenAPI spec from production ([158f8fd](https://github.com/sentdm/sent-dm-csharp/commit/158f8fd3ac30e8ddd9fa2e86ce19cc1a432c9ff8))
* **webhooks:** version 1 webhooks are retired; webhook_version is deprecated and ignored, and sender_profile is no longer returned ([62b173a](https://github.com/sentdm/sent-dm-csharp/commit/62b173ac14545df9759855281543da7073556700))

## [0.49.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.48.0...v0.49.0) (2026-11-24)


### ⚠ BREAKING CHANGES

* **api:** markets move to channels.markets and 10DLC numbers to markets.add_numbers

### Features

* **api:** markets move to channels.markets and 10DLC numbers to markets.add_numbers ([c8a1278](https://github.com/sentdm/sent-dm-csharp/commit/c8a1278c3a27db3b2ea465def4b1bb1e41663eb0))

## [0.48.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.47.0...v0.48.0) (2026-11-12)


### Features

* **api:** methods for the US 10DLC campaigns, numbers and market compliance ([63441ec](https://github.com/sentdm/sent-dm-csharp/commit/63441ec289f2b355c7b3b427e37e708263faee56))

## [0.47.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.46.0...v0.47.0) (2026-11-12)


### ⚠ BREAKING CHANGES

* **api:** sync OpenAPI spec from production

### Features

* **api:** sync OpenAPI spec from production ([9b15c70](https://github.com/sentdm/sent-dm-csharp/commit/9b15c7019aa044541a12c45b8b4657927dbf2f4d))

## [0.46.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.45.0...v0.46.0) (2026-11-06)


### ⚠ BREAKING CHANGES

* **api:** stable names for shared models; typed methods for sender profiles, channels, compliance requirements and message cancel

### Features

* **api:** stable names for shared models; typed methods for sender profiles, channels, compliance requirements and message cancel ([3f80ad2](https://github.com/sentdm/sent-dm-csharp/commit/3f80ad21d5478d6591885be7a667fc5121218f2a))

## [0.45.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.44.0...v0.45.0) (2026-11-05)


### Features

* **api:** sync OpenAPI spec from production ([057c61f](https://github.com/sentdm/sent-dm-csharp/commit/057c61fc4ecb1cb47fa3334ff1793d4bfca42081))

## [0.44.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.43.2...v0.44.0) (2026-11-03)


### ⚠ BREAKING CHANGES

* **api:** in `Sentdm.Models.Messages`, the type of `MessageSendResponse.Data` is now `Data` (was `MessageSendResponseData`), and the type of `MessageRetrieveActivitiesResponse.Data` is now `MessageRetrieveActivitiesResponseData` (was `Data`). Code that reads `response.Data` and its members is unaffected. Code that names either type needs the new name; the compiler points at every place.

### Features

* **api:** add messages.resend to resend a message on its id ([bb36139](https://github.com/sentdm/sent-dm-csharp/commit/bb36139c1904d273f4a8598863d69e72d885f862))


### Refactors

* **api:** rename the nested data types of two message responses ([4ca1852](https://github.com/sentdm/sent-dm-csharp/commit/4ca18529c06fb6f72e9333e9fe2386abe359197d))

## [0.43.2](https://github.com/sentdm/sent-dm-csharp/compare/v0.43.1...v0.43.2) (2026-10-30)


### Documentation

* **api:** describe the default body type on template bodies ([cfd715c](https://github.com/sentdm/sent-dm-csharp/commit/cfd715cede31048034bb0808fb0551f9d096a05f))

## [0.43.1](https://github.com/sentdm/sent-dm-csharp/compare/v0.43.0...v0.43.1) (2026-10-30)


### Chores

* **repo:** add the contributor contract and review rubric ([b40fa45](https://github.com/sentdm/sent-dm-csharp/commit/b40fa455f8290c1ebbcc80d15e8577bad47afee3))
* **repo:** add the contributor contract and the review workflow ([a91a0ec](https://github.com/sentdm/sent-dm-csharp/commit/a91a0ec7433cec85c113a6fadbc0337c71fbfcd1))
* **repo:** rely on the managed Claude Code Review, drop the workflow ([d0c7334](https://github.com/sentdm/sent-dm-csharp/commit/d0c7334f55532807e844c9e44718f40cda465ebb))

## [0.43.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.42.0...v0.43.0) (2026-10-28)


### Features

* **api:** add voice agents, the voice catalogue and agent_id ([c7f0138](https://github.com/sentdm/sent-dm-csharp/commit/c7f0138ee12f53c24e98deefa2d5dc9528cf37f6))
* **api:** sync OpenAPI spec from production ([3c34fab](https://github.com/sentdm/sent-dm-csharp/commit/3c34fab079ae566c0018c4e84c6579405c38a964))

## [0.42.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.41.0...v0.42.0) (2026-10-23)


### ⚠ BREAKING CHANGES

* **api:** move calls and voice tokens under the voice resource

### Features

* **api:** move calls and voice tokens under the voice resource ([2756f52](https://github.com/sentdm/sent-dm-csharp/commit/2756f52f3941fa7ef0cb719467efda297bc483d0))

## [0.41.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.40.0...v0.41.0) (2026-10-20)


### Features

* **api:** sync generated SDKs from the committed spec ([2cb098c](https://github.com/sentdm/sent-dm-csharp/commit/2cb098cfe5b09d9f2c406935c612111b80017a6a))

## [0.40.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.39.0...v0.40.0) (2026-10-09)


### Features

* **api:** sync OpenAPI spec from production ([880eb09](https://github.com/sentdm/sent-dm-csharp/commit/880eb09f9e8e2f411dd56d1b9ed70d17451e6a31))

## [0.39.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.38.0...v0.39.0) (2026-10-06)


### Features

* **api:** sync OpenAPI spec from production ([5210dc5](https://github.com/sentdm/sent-dm-csharp/commit/5210dc58afaf321ff499f96ccaee8f8c2cf6f851))

## [0.38.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.37.0...v0.38.0) (2026-10-01)


### Features

* **api:** add voice and calls endpoints to the SDKs ([ce96e2b](https://github.com/sentdm/sent-dm-csharp/commit/ce96e2b2c2cc2707e7b4649da5827f73337e8efd))

## [0.37.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.36.0...v0.37.0) (2026-09-30)


### Features

* **api:** sync OpenAPI spec from production ([d08c6a6](https://github.com/sentdm/sent-dm-csharp/commit/d08c6a6df3dd2ffa219dd3e3f781b91a03f248e7))

## [0.36.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.35.0...v0.36.0) (2026-09-30)


### Features

* **api:** sync OpenAPI spec from production ([c880ab2](https://github.com/sentdm/sent-dm-csharp/commit/c880ab2415a2828a36d8cc49ef7a79db532ec5cb))
* **api:** sync OpenAPI spec from production ([779fae3](https://github.com/sentdm/sent-dm-csharp/commit/779fae3865f03c5f8e49ecafe3f25036fc1a84bb))

## [0.35.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.34.0...v0.35.0) (2026-09-18)


### Features

* **api:** sync OpenAPI spec from production ([2785ead](https://github.com/sentdm/sent-dm-csharp/commit/2785ead871d716a6621683fa4e4938b4125be40b))

## [0.34.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.33.0...v0.34.0) (2026-09-10)


### Highlights

The contacts, templates, webhooks, webhook events, conversations, and conversation messages list methods now return a page you can iterate instead of a single response body. Iterate the result and the SDK fetches each page as it goes. This changes those methods' return type, so code that read the response body directly needs to iterate the page, or read its items, instead.

`page` and `page_size` are now optional on those calls. You don't have to pass them to list anything.

### Features

* **api:** configure page_number pagination for the v3 list endpoints ([a568d44](https://github.com/sentdm/sent-dm-csharp/commit/a568d4452cbdff299fb6d96f12c67556895ae429))

## [0.33.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.32.0...v0.33.0) (2026-09-09)


### Highlights

This release is breaking for the webhook endpoints. Webhook responses now use one shared model instead of a separate type per operation: the create, retrieve, update and toggle-status response types are gone, and all four now return the shared webhook API response model (`ApiResponseWebhook`, in this language's casing). If your code references one of the removed types, or its nested data, error or meta members, point it at the shared model. The list, list-event-types, list-events, rotate-secret and test responses are unchanged, because each returns a different envelope.

### Features

* **api:** repoint dangling model refs at current v3 schema names ([245d2c9](https://github.com/sentdm/sent-dm-csharp/commit/245d2c99b1c99576cabb46894e77be5da0c4d963))

## [0.32.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.31.0...v0.32.0) (2026-09-06)


### Features

* **api:** sync OpenAPI spec from production ([69bd3a5](https://github.com/sentdm/sent-dm-csharp/commit/69bd3a551328514212b599c6729dbea666f58092))

## [0.31.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.30.0...v0.31.0) (2026-08-31)


### Features

* **api:** sync OpenAPI spec from production ([55e74e5](https://github.com/sentdm/sent-dm-csharp/commit/55e74e5d3f3e07ad2092ea614edd38170a90e45b))
* **api:** sync OpenAPI spec from production ([1edd834](https://github.com/sentdm/sent-dm-csharp/commit/1edd8344adcda8a986791d2a07ad2df5fe851f25))

## [0.30.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.29.0...v0.30.0) (2026-08-17)


### Highlights

Webhook payloads are now typed. The events Sent POSTs to your endpoint — `MessageEvent`, `InboundMessageEvent` and `TemplateEvent`, each with its own payload type — are generated types you can deserialize into, instead of a shape you had to hand-write from the docs.

The webhook delivery log is typed too. `event_data` on `GET /v3/webhooks/{id}/events` returns the exact envelope that was delivered, and now describes itself as one of those three rather than an opaque object.

Also in this release:

- `csp_id` on the brand object is deprecated and will be removed in a later release. It identifies the Campaign Service Provider that registered the brand, which is Sent, so the value is the same for every account. There is no replacement. Your own TCR identifiers, `tcr_brand_id` and `universal_ein`, are unaffected.
- Corrected descriptions for blocked sends, which now name the cases that gate a send before any delivery attempt: insufficient balance, a template not approved for sending, and free-form content with no open conversation.
- `campaign.volume` documents what an omitted value does. Leave it out and the campaign registers as standard, the higher-fee tier, with no error.

### Features

* **api:** sync OpenAPI spec from production ([46fa794](https://github.com/sentdm/sent-dm-csharp/commit/46fa79437c701d5ce32648d3f788d1839f2f06e7))
* **api:** sync OpenAPI spec from production ([40b8565](https://github.com/sentdm/sent-dm-csharp/commit/40b856515f1c3572d85b8476f59546dde0202d9b))
* **api:** sync OpenAPI spec from production ([07293b0](https://github.com/sentdm/sent-dm-csharp/commit/07293b07be955cceebbb2b921a076f658c4e7dea))
* **sdk:** expose the delivered webhook payloads as models ([9790fea](https://github.com/sentdm/sent-dm-csharp/commit/9790fea4daacc3320f4f50e5dc2e2d0908aefb30))


### Chores

* add eager seal-dispatch workflow ([05c0522](https://github.com/sentdm/sent-dm-csharp/commit/05c052246e0067028462f9ae5fe8a16955da85e1))

## [0.29.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.28.0...v0.29.0) (2026-08-08)


### Features

* **api:** sync OpenAPI spec from production ([305150e](https://github.com/sentdm/sent-dm-csharp/commit/305150ed2ff198394407de197243be483543dc5d))


### Chores

* mark GitHub Releases as stable releases (prerelease: false) ([c51506b](https://github.com/sentdm/sent-dm-csharp/commit/c51506b0b2c2cf722c3a3b352dbbfb0aa51c0248))

## [0.28.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.27.0...v0.28.0) (2026-07-07)


### Features

* enable release-please releases and back-sync trigger ([f18de8b](https://github.com/sentdm/sent-dm-csharp/commit/f18de8bbe446abde6f3a91cb277e292fb1831080))
* initial stlc build ([3212429](https://github.com/sentdm/sent-dm-csharp/commit/3212429aa1a128c7038646f63915cd6019bd7e3f))


### Chores

* add promote, back-sync, and trunk-lock workflows ([caff6e3](https://github.com/sentdm/sent-dm-csharp/commit/caff6e30885ed90586fa68bfacc3c1a833918af9))
* add release back-sync trigger workflow ([01c5d03](https://github.com/sentdm/sent-dm-csharp/commit/01c5d0331504aae5be73aaa8e7ad2a47d51b6de8))

## 0.27.0 (2026-07-02)

Full Changelog: [v0.26.0...v0.27.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.26.0...v0.27.0)

### Features

* **api:** api update ([6d6c64e](https://github.com/sentdm/sent-dm-csharp/commit/6d6c64e7d0f55c927fd86c942ec62a8b05d5bca4))

## 0.26.0 (2026-06-30)

Full Changelog: [v0.25.1...v0.26.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.25.1...v0.26.0)

### Features

* **api:** api update ([4c9cb22](https://github.com/sentdm/sent-dm-csharp/commit/4c9cb2207db1a37e6b8df449a8808791862358f1))
* **api:** api update ([fb49021](https://github.com/sentdm/sent-dm-csharp/commit/fb49021349071ef73c2c528c029d7213ed766a8a))

## 0.25.1 (2026-06-04)

Full Changelog: [v0.25.0...v0.25.1](https://github.com/sentdm/sent-dm-csharp/compare/v0.25.0...v0.25.1)

### Bug Fixes

* **csharp:** resolve ambiguity in parsing query strings ([8c3b2c7](https://github.com/sentdm/sent-dm-csharp/commit/8c3b2c760e4be30a002e1600871f11b33fe01ae0))

## 0.25.0 (2026-05-21)

Full Changelog: [v0.24.0...v0.25.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.24.0...v0.25.0)

### Features

* **api:** api update ([002eb62](https://github.com/sentdm/sent-dm-csharp/commit/002eb62ea8b693fa51b472ee58eccaf03c3d72b5))
* **api:** api update ([38a96c5](https://github.com/sentdm/sent-dm-csharp/commit/38a96c5671c5bf0d5c9e427f37d6a1c1a5e69014))

## 0.24.0 (2026-05-14)

Full Changelog: [v0.23.0...v0.24.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.23.0...v0.24.0)

### Features

* **api:** manual updates ([c85cb37](https://github.com/sentdm/sent-dm-csharp/commit/c85cb37831938de3b26ebfd16fac2bd2efb6345a))

## 0.23.0 (2026-05-14)

Full Changelog: [v0.22.1...v0.23.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.22.1...v0.23.0)

### Features

* **api:** api update ([aea717d](https://github.com/sentdm/sent-dm-csharp/commit/aea717df7b1d19e3611e1ea38749104afca3c51b))

## 0.22.1 (2026-05-12)

Full Changelog: [v0.22.0...v0.22.1](https://github.com/sentdm/sent-dm-csharp/compare/v0.22.0...v0.22.1)

### Bug Fixes

* **internal:** disable default HttpClient timeout as we have our own ([86292c6](https://github.com/sentdm/sent-dm-csharp/commit/86292c63bc8fab8d23df93ba5073970cbaf8ea26))

## 0.22.0 (2026-04-29)

Full Changelog: [v0.21.0...v0.22.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.21.0...v0.22.0)

### Features

* **api:** api update ([73efe07](https://github.com/sentdm/sent-dm-csharp/commit/73efe0722e315f6ebba2c1181ef497ccad16dc01))

## 0.21.0 (2026-04-29)

Full Changelog: [v0.20.0...v0.21.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.20.0...v0.21.0)

### Features

* **api:** manual updates ([dd209a7](https://github.com/sentdm/sent-dm-csharp/commit/dd209a7da952e29c9c08de5f6cd3c7371a4afcc5))

## 0.20.0 (2026-04-28)

Full Changelog: [v0.19.0...v0.20.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.19.0...v0.20.0)

### Features

* support setting headers via env ([8572c56](https://github.com/sentdm/sent-dm-csharp/commit/8572c566d79471203c3357387003485500c14ddd))

## 0.19.0 (2026-04-21)

Full Changelog: [v0.18.0...v0.19.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.18.0...v0.19.0)

### Features

* **api:** api update ([9466833](https://github.com/sentdm/sent-dm-csharp/commit/9466833a5fc4b1075d805ba771c861da8686005f))

## 0.18.0 (2026-04-20)

Full Changelog: [v0.17.1...v0.18.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.17.1...v0.18.0)

### Features

* **api:** api update ([7aa13fa](https://github.com/sentdm/sent-dm-csharp/commit/7aa13fa3cbd1f7bdde53889430f6fe9d3d23643d))

## 0.17.1 (2026-04-20)

Full Changelog: [v0.17.0...v0.17.1](https://github.com/sentdm/sent-dm-csharp/compare/v0.17.0...v0.17.1)

### Bug Fixes

* **tests:** round-trip urls correctly ([5619e58](https://github.com/sentdm/sent-dm-csharp/commit/5619e5800f335f849ece08f5de3ef995d5cc0029))

## 0.17.0 (2026-04-07)

Full Changelog: [v0.16.0...v0.17.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.16.0...v0.17.0)

### Features

* **api:** api update ([65fc7b9](https://github.com/sentdm/sent-dm-csharp/commit/65fc7b910a74037e99528d7e3303506b28a7af93))

## 0.16.0 (2026-04-03)

Full Changelog: [v0.15.0...v0.16.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.15.0...v0.16.0)

### Features

* **client:** enable gzip decompression ([7267961](https://github.com/sentdm/sent-dm-csharp/commit/7267961b8af120a3a08a521238f26be764a7b430))


### Bug Fixes

* **client:** allow cancelling when enumerating over an http response ([64b0397](https://github.com/sentdm/sent-dm-csharp/commit/64b03977ae69a12cd5f61748eb88aaf222e29ee1))

## 0.15.0 (2026-03-31)

Full Changelog: [v0.14.0...v0.15.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.14.0...v0.15.0)

### Features

* **api:** manual updates ([e40a778](https://github.com/sentdm/sent-dm-csharp/commit/e40a778108e30f9d8345a5d5c751d557b115554f))

## 0.14.0 (2026-03-25)

Full Changelog: [v0.13.1...v0.14.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.13.1...v0.14.0)

### Features

* **api:** api update ([545ec2a](https://github.com/sentdm/sent-dm-csharp/commit/545ec2a4994d241fddf9eee13978c2d3c76a0de1))
* **api:** api update ([1b0cb5c](https://github.com/sentdm/sent-dm-csharp/commit/1b0cb5c21dbc252c8fc71e9aede5a9659acdcd7d))


### Bug Fixes

* **client:** handle path params correctly in `FromRawUnchecked` ([5945e33](https://github.com/sentdm/sent-dm-csharp/commit/5945e333cee59abc74c88ac7f1cffd0d75ea4526))
* **client:** handle root bodies in requests properly ([b46a3ac](https://github.com/sentdm/sent-dm-csharp/commit/b46a3ac3bd05f78ad3e3fb9ca2e33cf65ac6a91e))


### Chores

* **ci:** skip lint on metadata-only changes ([20a98ab](https://github.com/sentdm/sent-dm-csharp/commit/20a98abe8e5121bc37c099239fc7ba57ddd95f9d))
* **internal:** update gitignore ([c998676](https://github.com/sentdm/sent-dm-csharp/commit/c99867657c87f509ad16b58c0fea272bd8c50a09))

## 0.13.1 (2026-03-17)

Full Changelog: [v0.13.0...v0.13.1](https://github.com/sentdm/sent-dm-csharp/compare/v0.13.0...v0.13.1)

### Bug Fixes

* **docs:** make xml syntactically correct ([e377b83](https://github.com/sentdm/sent-dm-csharp/commit/e377b837ee8c424042bb241c3369111d719e5312))


### Chores

* **internal:** tweak CI branches ([6745e46](https://github.com/sentdm/sent-dm-csharp/commit/6745e464a9a75670a041dc3d7bda9b5eb3b59b08))

## 0.13.0 (2026-03-16)

Full Changelog: [v0.12.1...v0.13.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.12.1...v0.13.0)

### Features

* **api:** api update ([8f630b4](https://github.com/sentdm/sent-dm-csharp/commit/8f630b4b73ff6ddced41ab31e68628e369afd7b3))

## 0.12.1 (2026-03-12)

Full Changelog: [v0.12.0...v0.12.1](https://github.com/sentdm/sent-dm-csharp/compare/v0.12.0...v0.12.1)

### Chores

* **client:** update formatting ([236e8cc](https://github.com/sentdm/sent-dm-csharp/commit/236e8cc96b98c2822f530799bffa4cf2f4295e5d))

## 0.12.0 (2026-03-12)

Full Changelog: [v0.11.0...v0.12.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.11.0...v0.12.0)

### Features

* **api:** manual updates ([fe2ce85](https://github.com/sentdm/sent-dm-csharp/commit/fe2ce85eb0a9122558fd69efcece99e488a94df8))

## 0.11.0 (2026-03-12)

Full Changelog: [v0.10.0...v0.11.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.10.0...v0.11.0)

### Features

* **api:** api update ([fecec7a](https://github.com/sentdm/sent-dm-csharp/commit/fecec7ae23acdfd97fb825608b5c1ba7e58c8ed2))
* **api:** api update ([a6531ab](https://github.com/sentdm/sent-dm-csharp/commit/a6531ab318159061882d81863c72e3b62a482293))
* **api:** manual updates ([0ee1a78](https://github.com/sentdm/sent-dm-csharp/commit/0ee1a78aedd83b3834285fedc123b271a7e976e1))
* **api:** manual updates ([bc62a6d](https://github.com/sentdm/sent-dm-csharp/commit/bc62a6dea66346bd5a35dbca13478b7dedb1326c))

## 0.10.0 (2026-03-11)

Full Changelog: [v0.9.0...v0.10.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.9.0...v0.10.0)

### Features

* **api:** manual updates ([7795e1d](https://github.com/sentdm/sent-dm-csharp/commit/7795e1df686325eca06adf06e960183c9e207c98))

## 0.9.0 (2026-03-11)

Full Changelog: [v0.8.0...v0.9.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.8.0...v0.9.0)

### Features

* **api:** manual updates ([2fa894a](https://github.com/sentdm/sent-dm-csharp/commit/2fa894aa22c6eec206a727f97feb5403f672a22e))

## 0.8.0 (2026-03-11)

Full Changelog: [v0.7.1...v0.8.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.7.1...v0.8.0)

### Features

* **api:** api update ([f838371](https://github.com/sentdm/sent-dm-csharp/commit/f838371312d447652337868df176b3ec6de03555))

## 0.7.1 (2026-03-11)

Full Changelog: [v0.7.0...v0.7.1](https://github.com/sentdm/sent-dm-csharp/compare/v0.7.0...v0.7.1)

### Chores

* **docs:** add undocumented parameters to readme ([53b1f40](https://github.com/sentdm/sent-dm-csharp/commit/53b1f40eb820fe9fc9c902260e3d0914f488c501))
* **internal:** codegen related update ([6079fe5](https://github.com/sentdm/sent-dm-csharp/commit/6079fe5436bd06c9a52a00193d6be9c3d85dc172))
* **tests:** add tests for retry logic ([04f5606](https://github.com/sentdm/sent-dm-csharp/commit/04f56063116172b4976fd75d4335c8c53dc9803d))


### Documentation

* remove typo in README.md ([4a84a8b](https://github.com/sentdm/sent-dm-csharp/commit/4a84a8bd4efee6a78c11375fc1ac6104ca165121))

## 0.7.0 (2026-02-18)

Full Changelog: [v0.6.0...v0.7.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.6.0...v0.7.0)

### Features

* **api:** manual updates ([ec725ba](https://github.com/sentdm/sent-dm-csharp/commit/ec725ba6729a1b109917e3e22ca8cdd8f44cc12b))
* **api:** manual updates ([5cab737](https://github.com/sentdm/sent-dm-csharp/commit/5cab73794a88c65ae420110e2946345de341daab))
* **api:** manual updates ([f207ab0](https://github.com/sentdm/sent-dm-csharp/commit/f207ab060897a9163342ad11d17eb75c8a3bb96d))

## 0.6.0 (2026-02-16)

Full Changelog: [v0.5.0...v0.6.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.5.0...v0.6.0)

### Features

* **api:** manual updates ([fb1bcd2](https://github.com/sentdm/sent-dm-csharp/commit/fb1bcd29652b4be1dee6a9dd30555ce57e477638))

## 0.5.0 (2026-02-16)

Full Changelog: [v0.4.1...v0.5.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.4.1...v0.5.0)

### Features

* **client:** add equality and tostring for multipart data ([6687740](https://github.com/sentdm/sent-dm-csharp/commit/66877400d3374218d3960dd463bc8418397341af))

## 0.4.1 (2026-02-12)

Full Changelog: [v0.4.0...v0.4.1](https://github.com/sentdm/sent-dm-csharp/compare/v0.4.0...v0.4.1)

### Bug Fixes

* **client:** improve behaviour for comma-delimited binary content in multipart requests ([a19ffd6](https://github.com/sentdm/sent-dm-csharp/commit/a19ffd64313e969b998ab210947beed2ac9f2c5f))

## 0.4.0 (2026-02-10)

Full Changelog: [v0.3.1...v0.4.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.3.1...v0.4.0)

### Features

* **api:** api update ([6b697b2](https://github.com/sentdm/sent-dm-csharp/commit/6b697b276f2cc88f1982e8308f42453f7056572d))

## 0.3.1 (2026-01-30)

Full Changelog: [v0.3.0...v0.3.1](https://github.com/sentdm/sent-dm-csharp/compare/v0.3.0...v0.3.1)

### Chores

* **internal:** ignore stainless-internal artifacts ([290c1a5](https://github.com/sentdm/sent-dm-csharp/commit/290c1a5959e7edb23fb98205bba5554bd8bdd7cb))

## 0.3.0 (2026-01-28)

Full Changelog: [v0.2.0...v0.3.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.2.0...v0.3.0)

### Features

* **api:** manual updates ([6b08dec](https://github.com/sentdm/sent-dm-csharp/commit/6b08dec72f8acd604465e5ed8ede9f581c80e94c))

## 0.2.0 (2026-01-28)

Full Changelog: [v0.1.0...v0.2.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.1.0...v0.2.0)

### Features

* **api:** manual updates ([dfea8ad](https://github.com/sentdm/sent-dm-csharp/commit/dfea8ad9e8d5c388a437dfcf6685f40ef6489f13))

## 0.1.0 (2026-01-28)

Full Changelog: [v0.0.2...v0.1.0](https://github.com/sentdm/sent-dm-csharp/compare/v0.0.2...v0.1.0)

### Features

* **api:** manual updates ([b8b3d2f](https://github.com/sentdm/sent-dm-csharp/commit/b8b3d2fb2508c8281690ec12390aed53a6e85b8f))

## 0.0.2 (2026-01-28)

Full Changelog: [v0.0.1...v0.0.2](https://github.com/sentdm/sent-dm-csharp/compare/v0.0.1...v0.0.2)

### Chores

* sync repo ([293d91b](https://github.com/sentdm/sent-dm-csharp/commit/293d91b8921e358313866dc7bacc2eacd89805a5))
* update SDK settings ([ab9146c](https://github.com/sentdm/sent-dm-csharp/commit/ab9146ca3e5d10548df050d36b472ed004f2d7bc))
* update SDK settings ([9faecbb](https://github.com/sentdm/sent-dm-csharp/commit/9faecbbe599dbf1bd5a9c26d709832602d67a57b))
