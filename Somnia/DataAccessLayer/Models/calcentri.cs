using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Deroghe calendario per centri di lavoro
/// </summary>
[PrimaryKey("codditt", "ca_codcent", "ca_mese", "ca_giorno", "ca_anno")]
[Table("calcentri")]
public partial class calcentri
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Centro sul quale applicare la deroga
    /// </summary>
    [Key]
    public short ca_codcent { get; set; }

    /// <summary>
    /// Mese in oggetto
    /// </summary>
    [Key]
    public short ca_mese { get; set; }

    /// <summary>
    /// Giorno in oggetto
    /// </summary>
    [Key]
    public short ca_giorno { get; set; }

    /// <summary>
    /// Anno in esame
    /// </summary>
    [Key]
    public short ca_anno { get; set; }

    /// <summary>
    /// Tipo di giorno Lavorativo = &quot;L&quot; o Festivo = &quot;F&quot;
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_tipogio { get; set; } = null!;

    /// <summary>
    /// L=Lavorativo,F=Ferie,M=Malattia,G=Guasto,C=Chisura,E=FermoMacchina
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ca_causale { get; set; } = null!;

    /// <summary>
    /// Variazione capacità produttiva (Unità\Giorno)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_capacitaprod { get; set; }

    /// <summary>
    /// Variazione Coefficiente Risorse che lavorano sul centro
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ca_coeffrisorse { get; set; }
}
