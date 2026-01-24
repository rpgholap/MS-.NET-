package com.rationportal.enums;

import com.fasterxml.jackson.annotation.JsonCreator;
import com.fasterxml.jackson.annotation.JsonValue;

public enum GrainType {
    RICE("Rice"),
    WHEAT("Wheat"),
    SUGAR("Sugar"),
    OIL("Oil");

    private final String label;

    GrainType(String label) {
        this.label = label;
    }

    @JsonValue
    public String getLabel() {
        return label;
    }

    @JsonCreator
    public static GrainType fromValue(String value) {
        for (GrainType type : values()) {
            if (type.label.equalsIgnoreCase(value)) {
                return type;
            }
        }
        throw new IllegalArgumentException("Invalid grain type: " + value);
    }
}
