package com.rationportal.enums;

import com.fasterxml.jackson.annotation.JsonCreator;
import com.fasterxml.jackson.annotation.JsonValue;

public enum AllocationStatus {
    PENDING("Pending"),
    CONFIRMED("Confirmed");

    private final String label;

    AllocationStatus(String label) {
        this.label = label;
    }

    @JsonValue
    public String getLabel() {
        return label;
    }

    @JsonCreator
    public static AllocationStatus fromValue(String value) {
        for (AllocationStatus status : values()) {
            if (status.label.equalsIgnoreCase(value)) {
                return status;
            }
        }
        throw new IllegalArgumentException("Invalid allocation status: " + value);
    }
}
