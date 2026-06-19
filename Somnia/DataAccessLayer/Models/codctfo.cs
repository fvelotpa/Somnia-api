using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici attribuiti da Clienti alle voci di commessa
/// </summary>
[PrimaryKey("ctf_conto", "ctf_codctas", "codditt")]
[Table("codctfo")]
public partial class codctfo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice cliente
    /// </summary>
    [Key]
    public int ctf_conto { get; set; }

    /// <summary>
    /// Codice voce di commessa
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string ctf_codctas { get; set; } = null!;

    /// <summary>
    /// Codice attribuito da cliente
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string ctf_codctfo { get; set; } = null!;

    /// <summary>
    /// Note, descrizione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ctf_desnote { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ctf_ultagg { get; set; }

    /// <summary>
    /// Nome ultimo utente che ha ins/mod il record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ctf_opnome { get; set; }

    [ForeignKey("ctf_codctas, codditt")]
    [InverseProperty("codctfos")]
    public virtual tabcta tabcta { get; set; } = null!;
}
