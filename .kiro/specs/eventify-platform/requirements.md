# Requirements Document

## Introduction

Eventify is a template-driven web platform that enables users to create and share structured digital event programs for occasions such as funerals, weddings, church services, parties, and similar celebrations. The platform replaces printed programs with a mobile-first, shareable digital experience. Users select from predefined templates, fill in structured content sections, and share their program via a unique URL or QR code. This document covers the MVP scope — enough to validate the concept and user flow end-to-end.

## Glossary

- **Eventify**: The web platform being described in this document.
- **User**: A registered account holder who creates and manages event programs.
- **Guest**: An unauthenticated visitor who views a published event program via a shared link.
- **Admin**: A privileged Eventify operator who manages templates, users, and platform configuration.
- **Event**: A specific occasion (e.g. funeral, wedding, church service) for which a program is created.
- **Program**: A structured digital document generated from a template for a specific event.
- **Template**: A predefined, event-type-specific layout containing ordered sections relevant to that event type.
- **Section**: A discrete content block within a template (e.g. Order of Service, Eulogy, Gallery).
- **Dashboard**: The authenticated user's home screen listing all their programs.
- **Shareable_URL**: A unique, publicly accessible web address for a published program.
- **QR_Code**: A machine-readable image encoding the Shareable_URL for a program.
- **Auth_Service**: The component responsible for user registration, login, and session management.
- **Program_Builder**: The component that handles event creation, template selection, section editing, and program publishing.
- **Media_Service**: The component responsible for image upload, validation, and storage.
- **Viewer**: The component that renders a published program to Guests via a Shareable_URL.
- **Admin_Console**: The component through which Admins manage templates, users, and pricing.
- **Pricing_Engine**: The component that evaluates and enforces pricing rules for programs and templates.

---

## Requirements

### Requirement 1: User Registration and Login

**User Story:** As a visitor, I want to register for an account and log in securely, so that I can create and manage my event programs.

#### Acceptance Criteria

1. THE Auth_Service SHALL provide a registration form that collects a unique email address and a password.
2. WHEN a user submits a registration form, THE Auth_Service SHALL store the password as a cryptographic hash using a modern hashing algorithm (e.g. bcrypt or Argon2).
3. WHEN a user submits valid credentials on the login form, THE Auth_Service SHALL create an authenticated session and redirect the user to the Dashboard.
4. IF a user submits an email address that is already registered, THEN THE Auth_Service SHALL display an error message indicating the email is already in use.
5. IF a user submits invalid credentials on the login form, THEN THE Auth_Service SHALL display a generic error message without revealing which field is incorrect.
6. WHEN an authenticated session expires or the user logs out, THE Auth_Service SHALL invalidate the session token and redirect the user to the login page.
7. THE Auth_Service SHALL enforce a minimum password length of 8 characters.

---

### Requirement 2: User Dashboard

**User Story:** As a logged-in user, I want a dashboard that lists all my programs, so that I can manage them from one place.

#### Acceptance Criteria

1. WHEN a user authenticates successfully, THE Dashboard SHALL display all programs belonging to that user, ordered by most recently modified.
2. THE Dashboard SHALL display the event name, event type, creation date, and published status for each program.
3. WHEN a user selects a program on the Dashboard, THE Dashboard SHALL navigate the user to the Program_Builder for that program.
4. WHEN a user chooses to delete a program, THE Dashboard SHALL prompt the user for confirmation before permanently removing the program.
5. WHEN a user confirms deletion, THE Dashboard SHALL remove the program and all associated media from storage.
6. WHEN a user chooses to duplicate a program, THE Dashboard SHALL create a copy of the program with all sections and content, appending "(Copy)" to the event name.
7. IF a user has no programs, THEN THE Dashboard SHALL display a prompt encouraging the user to create their first program.

---

### Requirement 3: Event Creation

**User Story:** As a logged-in user, I want to create a new event by providing key details and selecting an event type, so that I can start building a program.

#### Acceptance Criteria

1. THE Program_Builder SHALL provide a creation form that collects an event name, event type, event date, and an optional venue name.
2. WHEN a user submits the creation form, THE Program_Builder SHALL associate the new event with the authenticated user's account.
3. WHEN a user selects an event type, THE Program_Builder SHALL present only the templates available for that event type.
4. THE Program_Builder SHALL support at minimum the following event types: Funeral, Wedding, Church Service, and Celebration.
5. WHEN a user submits the creation form with all required fields, THE Program_Builder SHALL navigate the user to template selection for the chosen event type.
6. IF a user submits the creation form with a missing required field, THEN THE Program_Builder SHALL display a field-level validation error without submitting the form.

---

### Requirement 4: Template Selection

**User Story:** As a user creating an event, I want to choose from predefined templates for my event type, so that I start with a relevant structure.

#### Acceptance Criteria

1. THE Program_Builder SHALL display all active templates for the selected event type as selectable options.
2. WHEN a user selects a template, THE Program_Builder SHALL display a preview of the template's sections before the user confirms.
3. WHEN a user confirms a template selection, THE Program_Builder SHALL instantiate a program from that template and open the section editor.
4. WHERE a template is marked as paid, THE Program_Builder SHALL display the price and require payment confirmation before instantiating the program.
5. THE Program_Builder SHALL display at least one free template for each supported event type.

---

### Requirement 5: Section Editing

**User Story:** As a user building a program, I want to edit, reorder, and toggle sections, so that the program reflects the actual event.

#### Acceptance Criteria

1. THE Program_Builder SHALL display all sections defined by the selected template in their default order.
2. WHEN a user edits a text field within a section, THE Program_Builder SHALL save the change automatically without requiring a manual save action.
3. WHEN a user reorders sections using drag-and-drop or up/down controls, THE Program_Builder SHALL persist the new section order.
4. WHEN a user disables a section, THE Program_Builder SHALL hide that section from the published program without deleting its content.
5. WHEN a user re-enables a disabled section, THE Program_Builder SHALL restore the section with its previously saved content.
6. THE Program_Builder SHALL not allow users to modify the visual layout, fonts, or colour scheme of a template.
7. IF a required section is disabled by the user, THEN THE Program_Builder SHALL display a warning indicating the section is required for publishing.

---

### Requirement 6: Image Uploads and Media

**User Story:** As a user, I want to upload photos and logos to my program, so that the program is personalised and visually meaningful.

#### Acceptance Criteria

1. THE Media_Service SHALL accept image uploads in JPEG, PNG, and WebP formats.
2. IF a user attempts to upload a file that is not JPEG, PNG, or WebP, THEN THE Media_Service SHALL reject the upload and display an error message stating the accepted formats.
3. IF a user attempts to upload a file exceeding 5 MB, THEN THE Media_Service SHALL reject the upload and display an error message stating the maximum file size.
4. WHEN a valid image is uploaded, THE Media_Service SHALL store the image and return a URL for display within the program section.
5. WHEN a program is deleted, THE Media_Service SHALL delete all images associated with that program.
6. THE Program_Builder SHALL support a gallery section that displays multiple uploaded images in a grid layout.

---

### Requirement 7: Program Publishing and Shareable URL

**User Story:** As a user, I want to publish my program and share it via a unique link, so that attendees can view it on their devices.

#### Acceptance Criteria

1. WHEN a user publishes a program, THE Program_Builder SHALL generate a unique Shareable_URL for that program.
2. THE Shareable_URL SHALL remain stable and not change after subsequent edits to the program.
3. WHEN a Guest navigates to a valid Shareable_URL, THE Viewer SHALL render the published program.
4. WHEN a user unpublishes a program, THE Viewer SHALL return an appropriate not-found response to any Guest attempting to access the Shareable_URL.
5. WHEN a user publishes a program, THE Program_Builder SHALL generate a QR_Code that encodes the Shareable_URL.
6. THE Program_Builder SHALL allow the user to download the QR_Code as a PNG image.

---

### Requirement 8: Password-Protected Programs

**User Story:** As a user, I want to optionally protect my program with a password, so that only invited attendees can view it.

#### Acceptance Criteria

1. WHERE a user enables password protection on a program, THE Program_Builder SHALL require the user to set a non-empty access password.
2. WHEN a Guest navigates to a password-protected Shareable_URL, THE Viewer SHALL display a password entry form before rendering the program.
3. WHEN a Guest submits the correct password, THE Viewer SHALL render the program and store a session token so the Guest is not prompted again during the same session.
4. IF a Guest submits an incorrect password, THEN THE Viewer SHALL display an error message and allow the Guest to retry.
5. THE Viewer SHALL not expose the access password in any client-side code or HTTP response.

---

### Requirement 9: Program Viewing Performance

**User Story:** As a guest viewing a program, I want the program to load quickly even on a slow mobile connection, so that I can access it without frustration at the event.

#### Acceptance Criteria

1. WHEN a Guest requests a published program, THE Viewer SHALL return a fully rendered page within 3 seconds on a simulated 3G network connection (approximately 1.5 Mbps download).
2. THE Viewer SHALL serve optimised images with a maximum display width of 1200 pixels, regardless of the original upload dimensions.
3. THE Viewer SHALL render correctly on viewport widths from 320 px to 1440 px.
4. THE Viewer SHALL not require the Guest to install any application or browser extension to view a program.

---

### Requirement 10: Admin Template Management

**User Story:** As an Admin, I want to create, edit, and manage templates, so that users always have relevant and well-structured options.

#### Acceptance Criteria

1. THE Admin_Console SHALL allow an Admin to create a new template by specifying a name, event type, and an ordered list of sections.
2. THE Admin_Console SHALL allow an Admin to edit the name, sections, and ordering of an existing template.
3. WHEN an Admin disables a template, THE Admin_Console SHALL prevent the template from appearing in template selection for new programs, while existing programs using that template remain unaffected.
4. THE Admin_Console SHALL allow an Admin to assign a template as free or set a fixed price in the platform's configured currency.
5. THE Admin_Console SHALL display a list of all templates with their event type, status (active/disabled), and pricing.

---

### Requirement 11: Admin User and Content Oversight

**User Story:** As an Admin, I want to view and manage user accounts and their programs, so that I can moderate content and support users.

#### Acceptance Criteria

1. THE Admin_Console SHALL display a searchable list of all registered users, showing email address, registration date, and program count.
2. WHEN an Admin deactivates a user account, THE Auth_Service SHALL prevent that user from logging in and SHALL unpublish all programs belonging to that user.
3. THE Admin_Console SHALL allow an Admin to view any program regardless of its published status.
4. WHEN an Admin deletes a program, THE Admin_Console SHALL remove the program and all associated media, following the same process as user-initiated deletion.

---

### Requirement 12: Monetisation — Pay-Per-Program and Paid Templates

**User Story:** As an Admin, I want to configure pricing for programs and templates, so that the platform can generate revenue.

#### Acceptance Criteria

1. THE Pricing_Engine SHALL support a pay-per-program pricing model where a user pays a configured fee before publishing a program.
2. THE Pricing_Engine SHALL support a per-template pricing model where individual templates carry a fixed price payable at template selection.
3. WHEN a user initiates a paid action, THE Pricing_Engine SHALL present a payment confirmation screen showing the amount before processing.
4. WHEN a payment is completed successfully, THE Pricing_Engine SHALL record the transaction and grant the user access to the paid resource.
5. IF a payment fails, THEN THE Pricing_Engine SHALL display an error message and not grant access to the paid resource.
6. THE Admin_Console SHALL allow an Admin to set, update, or remove the price for any template or the global pay-per-program fee.
7. THE Pricing_Engine SHALL allow an Admin to configure a zero price (free) for any template or the pay-per-program fee, effectively disabling that pricing gate.

---

### Requirement 13: Security and Data Protection

**User Story:** As a user, I want my account and data to be protected, so that my personal information and event content remain private.

#### Acceptance Criteria

1. THE Auth_Service SHALL transmit all authentication data exclusively over HTTPS.
2. THE Auth_Service SHALL implement protection against brute-force login attempts by rate-limiting login requests to a maximum of 10 attempts per IP address per 15-minute window.
3. THE Program_Builder SHALL enforce that only the owning user or an Admin can edit or delete a program.
4. THE Viewer SHALL enforce that only the owning user or an Admin can access an unpublished program.
5. THE Media_Service SHALL validate that uploaded files are genuine images by inspecting file content, not only the file extension.

---

### Requirement 14: Responsive Design

**User Story:** As a user or guest, I want the platform to work well on any device, so that I can create and view programs on my phone, tablet, or desktop.

#### Acceptance Criteria

1. THE Program_Builder SHALL render all editing controls and section content correctly on viewport widths from 320 px to 1440 px.
2. THE Dashboard SHALL render all program listings and action controls correctly on viewport widths from 320 px to 1440 px.
3. THE Viewer SHALL prioritise a mobile-first layout, ensuring primary content is accessible without horizontal scrolling on a 320 px viewport.
