using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tb_codcage", "codditt")]
[Table("TTSTVENA")]
public partial class TTSTVENA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice Agente
    /// </summary>
    [Key]
    public short tb_codcage { get; set; }

    /// <summary>
    /// Enasarco prograssivo totale ( ditta + agente )
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_enaspro { get; set; }

    /// <summary>
    /// Minimo da recuperare ( dal percedente periodo )
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_minrecu { get; set; }

    /// <summary>
    /// Enasarco periodo ( ditta + agente )
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_enasper { get; set; }

    /// <summary>
    /// Versamento enasarco effettivo nel periodo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_enasver { get; set; }

    /// <summary>
    /// enasarco periodo agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? tb_enagper { get; set; }

    /// <summary>
    /// enasarco periodo ditta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? tb_endtper { get; set; }

    /// <summary>
    /// enasarco progressivo agente
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? tb_enagpro { get; set; }

    /// <summary>
    /// enasarco progressivo ditta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? tb_endtpro { get; set; }

    /// <summary>
    /// Minimo rimasto per periodo successivo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? tb_minrim { get; set; }

    /// <summary>
    /// Provvigione del periodo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal? tb_proper { get; set; }
}
