using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Causali mov. cespiti
/// </summary>
[Table("tabcamc")]
public partial class tabcamc
{
    /// <summary>
    /// Codice causale mov.cespiti
    /// </summary>
    [Key]
    public short tb_codcamc { get; set; }

    /// <summary>
    /// Descrizione mov.cespiti
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_descamc { get; set; }

    /// <summary>
    /// tipo movimento  ( A=acquisto I=incremento M=ammortamento P=cess. parziale T=cess totale D=disinvestimento cioè eliminaz. dal ciclo R=rivalutaz. S=svalutaz. N=minusvalenze Q=plusvalenze Z=valori preced. X=rettifiche J=rival.2006)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipomov { get; set; } = null!;

    /// <summary>
    /// tipo cespite da generare (blank=non genera P=base, A=access R=riparaz.  L=leasing )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpcegen { get; set; } = null!;

    /// <summary>
    /// Segno  ( 1=in positivo  -1 = storno, es. note di accredito)
    /// </summary>
    public short tb_segno { get; set; }

    /// <summary>
    /// Automatismo descrizione movim. cespiti  (0=non interessa 1=tipo di ammortamento applicato )
    /// </summary>
    public short tb_autdescmov { get; set; }

    [InverseProperty("me_codcamcNavigation")]
    public virtual ICollection<movcesp> movcesps { get; set; } = new List<movcesp>();
}
