package com.rationportal.repository;

import com.rationportal.enums.AllocationStatus;
import com.rationportal.model.StockAllocation;
import org.springframework.data.jpa.repository.JpaRepository;

import java.util.List;

public interface StockAllocationRepository extends JpaRepository<StockAllocation, Long> {
    List<StockAllocation> findByShop_IdOrderByAllocationDateDesc(Long shopId);

    List<StockAllocation> findByShop_IdAndStatus(Long shopId, AllocationStatus status);
}
