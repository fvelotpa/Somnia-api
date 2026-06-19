using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("emf_user", "emf_email", "emf_progr")]
[Table("emailfirme")]
public partial class emailfirme
{
    /// <summary>
    /// Utente
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string emf_user { get; set; } = null!;

    /// <summary>
    /// Email
    /// </summary>
    [Key]
    [StringLength(100)]
    [Unicode(false)]
    public string emf_email { get; set; } = null!;

    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    public int emf_progr { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string emf_descr { get; set; } = null!;

    /// <summary>
    /// Firma
    /// </summary>
    [Unicode(false)]
    public string? emf_firmamail { get; set; }

    /// <summary>
    /// Default per invio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string emf_definvio { get; set; } = null!;

    /// <summary>
    /// Default risposta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string emf_defrisp { get; set; } = null!;
}
