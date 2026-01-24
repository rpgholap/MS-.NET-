package com.rationportal.repository;

import com.rationportal.enums.GrainType;
import com.rationportal.model.MonthlyEntitlement;
import org.springframework.data.jpa.repository.JpaRepository;

import java.util.Optional;

public interface MonthlyEntitlementRepository extends JpaRepository<MonthlyEntitlement, Long> {
    Optional<MonthlyEntitlement> findByGrainTypeAndMonthAndYear(GrainType grainType, Integer month, Integer year);
}
