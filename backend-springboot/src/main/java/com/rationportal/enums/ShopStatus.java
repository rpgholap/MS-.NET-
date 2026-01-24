package com.rationportal.enums;

import com.fasterxml.jackson.annotation.JsonCreator;
import com.fasterxml.jackson.annotation.JsonValue;

public enum ShopStatus {
    ACTIVE("Active"),
    INACTIVE("Inactive");

    private final String label;

    ShopStatus(String label) {
        this.label = label;
    }

    @JsonValue
    public String getLabel() {
        return label;
    }

    @JsonCreator
    public static ShopStatus fromValue(String value) {
        for (ShopStatus status : values()) {
            if (status.label.equalsIgnoreCase(value)) {
                return status;
            }
        }
        throw new IllegalArgumentException("Invalid shop status: " + value);
    }
}
