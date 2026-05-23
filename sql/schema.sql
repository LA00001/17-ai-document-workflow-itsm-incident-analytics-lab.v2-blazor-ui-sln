-- ITSM Incident Analytics Lab
-- PostgreSQL demo schema for incident analytics, RCA, action audit and management reporting.

CREATE TABLE itsm_incidents (
    incident_id          VARCHAR(32) PRIMARY KEY,
    opened_at            TIMESTAMP NOT NULL,
    resolved_at          TIMESTAMP NULL,
    severity             VARCHAR(16) NOT NULL,
    status               VARCHAR(32) NOT NULL,
    it_service           VARCHAR(128) NOT NULL,
    business_operation   VARCHAR(128) NULL,
    root_cause_category  VARCHAR(64) NULL,
    impact_level         VARCHAR(32) NOT NULL,
    owner_team           VARCHAR(128) NULL,
    sla_breached         BOOLEAN NOT NULL DEFAULT FALSE,
    customer_impact      BOOLEAN NOT NULL DEFAULT FALSE,
    resolution_summary   TEXT NULL
);

CREATE TABLE incident_actions (
    action_id            VARCHAR(32) PRIMARY KEY,
    incident_id          VARCHAR(32) NOT NULL REFERENCES itsm_incidents(incident_id),
    description          TEXT NOT NULL,
    owner                VARCHAR(128) NOT NULL,
    due_date             DATE NOT NULL,
    completed_at         DATE NULL,
    status               VARCHAR(32) NOT NULL,
    risk_level           VARCHAR(32) NOT NULL
);

CREATE INDEX idx_itsm_incidents_service ON itsm_incidents(it_service);
CREATE INDEX idx_itsm_incidents_severity ON itsm_incidents(severity);
CREATE INDEX idx_itsm_incidents_root_cause ON itsm_incidents(root_cause_category);
CREATE INDEX idx_itsm_incidents_sla ON itsm_incidents(sla_breached);
CREATE INDEX idx_incident_actions_due_date ON incident_actions(due_date);
