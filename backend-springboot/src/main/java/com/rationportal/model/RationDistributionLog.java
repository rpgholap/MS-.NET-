package com.rationportal.model;

import com.rationportal.enums.DistributionStatus;
import com.rationportal.enums.GrainType;
import jakarta.persistence.*;
import jakarta.validation.constraints.NotNull;

import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "ration_distribution_logs")
public class RationDistributionLog {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private Long id;

    @NotNull
    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "card_number", nullable = false)
    private RationCard rationCard;

    @NotNull
    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "shop_id", nullable = false)
    private RationShop shop;

    @NotNull
    @Enumerated(EnumType.STRING)
    @Column(nullable = false)
    private GrainType grainType;

    @NotNull
    @Column(nullable = false, precision = 12, scale = 2)
    private BigDecimal quantity;

    @NotNull
    @Column(nullable = false)
    private LocalDateTime distributionDate = LocalDateTime.now();

    @NotNull
    @Enumerated(EnumType.STRING)
    @Column(nullable = false)
    private DistributionStatus status = DistributionStatus.COMPLETED;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public RationCard getRationCard() {
        return rationCard;
    }

    public void setRationCard(RationCard rationCard) {
        this.rationCard = rationCard;
    }

    public RationShop getShop() {
        return shop;
    }

    public void setShop(RationShop shop) {
        this.shop = shop;
    }

    public GrainType getGrainType() {
        return grainType;
    }

    public void setGrainType(GrainType grainType) {
        this.grainType = grainType;
    }

    public BigDecimal getQuantity() {
        return quantity;
    }

    public void setQuantity(BigDecimal quantity) {
        this.quantity = quantity;
    }

    public LocalDateTime getDistributionDate() {
        return distributionDate;
    }

    public void setDistributionDate(LocalDateTime distributionDate) {
        this.distributionDate = distributionDate;
    }

    public DistributionStatus getStatus() {
        return status;
    }

    public void setStatus(DistributionStatus status) {
        this.status = status;
    }
}
