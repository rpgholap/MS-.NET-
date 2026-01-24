package com.rationportal.enums;

import com.fasterxml.jackson.annotation.JsonCreator;
import com.fasterxml.jackson.annotation.JsonValue;

public enum DistributionStatus {
    COMPLETED("Completed"),
    PENDING("Pending"),
    FAILED("Failed");

    private final String label;

    DistributionStatus(String label) {
        this.label = label;
    }

    @JsonValue
    public String getLabel() {
        return label;
    }

    @JsonCreator
    public static DistributionStatus fromValue(String value) {
        for (DistributionStatus status : values()) {
            if (status.label.equalsIgnoreCase(value)) {
                return status;
            }
        }
        throw new IllegalArgumentException("Invalid distribution status: " + value);
    }
}
