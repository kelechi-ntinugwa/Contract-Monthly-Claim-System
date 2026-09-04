using CMCS.Application.Interfaces;
using CMCS.Application.Services;
using CMCS.Domain.Entities;
using CMCS.Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace CMCS.Tests;

public class ClaimServiceTests
{
    private readonly Mock<IClaimRepository> _claimRepositoryMock;
    private readonly Mock<IAuditService> _auditServiceMock;
    private readonly ClaimService _claimService;

    public ClaimServiceTests()
    {
        _claimRepositoryMock = new Mock<IClaimRepository>();
        _auditServiceMock = new Mock<IAuditService>();
        var logger = new NullLogger<ClaimService>();
        _claimService = new ClaimService(_claimRepositoryMock.Object, _auditServiceMock.Object, logger);
    }

    [Fact]
    public async Task CreateClaimAsync_ShouldCreateClaimWithPendingStatus()
    {
        // Arrange
        string lecturerId = "user123";
        decimal hours = 10;
        decimal rate = 50;
        string notes = "Test notes";

        // Act
        var result = await _claimService.CreateClaimAsync(lecturerId, hours, rate, notes);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(ClaimStatus.Pending, result.Status);
        Assert.Equal(500, result.TotalAmount);
        _claimRepositoryMock.Verify(repo => repo.AddAsync(It.IsAny<Claim>()), Times.Once);
    }

    [Fact]
    public async Task ApproveClaimAsync_ShouldUpdateStatusToApproved()
    {
        // Arrange
        var claimId = 1;
        var claim = new Claim { Id = claimId, Status = ClaimStatus.Pending };
        _claimRepositoryMock.Setup(repo => repo.GetByIdAsync(claimId)).ReturnsAsync(claim);

        // Act
        await _claimService.ApproveClaimAsync(claimId);

        // Assert
        Assert.Equal(ClaimStatus.Approved, claim.Status);
        _claimRepositoryMock.Verify(repo => repo.UpdateAsync(claim), Times.Once);
    }

    [Fact]
    public async Task RejectClaimAsync_ShouldUpdateStatusToRejected()
    {
        // Arrange
        var claimId = 2;
        var claim = new Claim { Id = claimId, Status = ClaimStatus.Pending };
        _claimRepositoryMock.Setup(repo => repo.GetByIdAsync(claimId)).ReturnsAsync(claim);

        // Act
        await _claimService.RejectClaimAsync(claimId);

        // Assert
        Assert.Equal(ClaimStatus.Rejected, claim.Status);
        _claimRepositoryMock.Verify(repo => repo.UpdateAsync(claim), Times.Once);
    }

    [Fact]
    public async Task ApproveClaimAsync_ShouldThrowException_IfClaimNotFound()
    {
        // Arrange
        var claimId = 99;
        _claimRepositoryMock.Setup(repo => repo.GetByIdAsync(claimId)).ReturnsAsync((Claim?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _claimService.ApproveClaimAsync(claimId));
    }
}
