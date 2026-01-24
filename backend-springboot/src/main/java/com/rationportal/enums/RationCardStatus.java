package com.rationportal.enums;

import com.fasterxml.jackson.annotation.JsonCreator;
import com.fasterxml.jackson.annotation.JsonValue;

public enum RationCardStatus {
    ACTIVE("Active"),
    INACTIVE("Inactive");

    private final String label;

    RationCardStatus(String label) {
        this.label = label;
    }

    @JsonValue
    public String getLabel() {
        return label;
    }

    @JsonCreator
    public static RationCardStatus fromValue(String value) {
        for (RationCardStatus status : values()) {
            if (status.label.equalsIgnoreCase(value)) {
                return status;
            }
        }
        throw new IllegalArgumentException("Invalid ration card status: " + value);
    }
}
