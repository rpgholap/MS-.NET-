package com.rationportal.dto;

import jakarta.validation.constraints.Email;
import jakarta.validation.constraints.Max;
import jakarta.validation.constraints.Min;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;

public class AddCitizenRequest {
    @NotBlank
    @Size(min = 12, max = 12)
    private String cardNumber;

    @NotBlank
    @Email
    @Size(max = 150)
    private String citizenEmail;

    @NotBlank
    @Size(max = 100)
    private String headOfFamilyName;

    @NotNull
    @Min(1)
    @Max(20)
    private Integer familyMemberCount;

    @NotBlank
    @Size(max = 500)
    private String address;

    public String getCardNumber() {
        return cardNumber;
    }

    public void setCardNumber(String cardNumber) {
        this.cardNumber = cardNumber;
    }

    public String getCitizenEmail() {
        return citizenEmail;
    }

    public void setCitizenEmail(String citizenEmail) {
        this.citizenEmail = citizenEmail;
    }

    public String getHeadOfFamilyName() {
        return headOfFamilyName;
    }

    public void setHeadOfFamilyName(String headOfFamilyName) {
        this.headOfFamilyName = headOfFamilyName;
    }

    public Integer getFamilyMemberCount() {
        return familyMemberCount;
    }

    public void setFamilyMemberCount(Integer familyMemberCount) {
        this.familyMemberCount = familyMemberCount;
    }

    public String getAddress() {
        return address;
    }

    public void setAddress(String address) {
        this.address = address;
    }
}
