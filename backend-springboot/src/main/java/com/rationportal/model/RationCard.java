package com.rationportal.model;

import com.rationportal.enums.RationCardStatus;
import jakarta.persistence.*;
import jakarta.validation.constraints.Email;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;
import jakarta.validation.constraints.Size;

import java.time.LocalDateTime;

@Entity
@Table(name = "ration_cards")
public class RationCard {
    @Id
    @Column(length = 12)
    private String cardNumber;

    @NotBlank
    @Email
    @Size(max = 150)
    @Column(name = "citizen_email", nullable = false)
    private String citizenEmail;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "citizen_email", referencedColumnName = "email", insertable = false, updatable = false)
    private User citizen;

    @NotBlank
    @Size(max = 100)
    @Column(nullable = false)
    private String headOfFamilyName;

    @NotNull
    @Column(nullable = false)
    private Integer familyMemberCount;

    @NotBlank
    @Size(max = 500)
    @Column(nullable = false)
    private String address;

    @NotNull
    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "shop_id", nullable = false)
    private RationShop shop;

    @NotNull
    @Enumerated(EnumType.STRING)
    @Column(nullable = false)
    private RationCardStatus status = RationCardStatus.ACTIVE;

    @Column(nullable = false)
    private LocalDateTime issueDate = LocalDateTime.now();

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

    public User getCitizen() {
        return citizen;
    }

    public void setCitizen(User citizen) {
        this.citizen = citizen;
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

    public RationShop getShop() {
        return shop;
    }

    public void setShop(RationShop shop) {
        this.shop = shop;
    }

    public RationCardStatus getStatus() {
        return status;
    }

    public void setStatus(RationCardStatus status) {
        this.status = status;
    }

    public LocalDateTime getIssueDate() {
        return issueDate;
    }

    public void setIssueDate(LocalDateTime issueDate) {
        this.issueDate = issueDate;
    }
}
