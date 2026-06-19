using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Codici tributi
/// </summary>
[Table("tabtrib")]
public partial class tabtrib
{
    /// <summary>
    /// Cod. tributo
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string tb_codtrib { get; set; } = null!;

    /// <summary>
    /// Descrizione tributo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tb_destrib { get; set; }

    /// <summary>
    /// Tributo valido (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_valido { get; set; } = null!;

    /// <summary>
    /// Cod. tributo sanzione
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codsan { get; set; }

    /// <summary>
    /// Allegato 770 di riferimento
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? tb_allrif { get; set; }

    /// <summary>
    /// Esposizione su 770/ST: 0=non stampa, 1=rit.alla fonte, 2=assist.fiscale, 3=assist.fiscale SSN
    /// </summary>
    public short tb_allst { get; set; }

    /// <summary>
    /// F24: formato periodo di riferimento da indicare nella delega
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? tb_perrif { get; set; }

    /// <summary>
    /// F24 : 0=ness.esposiz./1=espos.num.rate/2=espos.regione/3=espos.provincia/4=espos.comune
    /// </summary>
    public short tb_espent { get; set; }

    /// <summary>
    /// F24: Arrotondamento: 0=deb-cred.al cent./1=deb.all&apos;unità/2=cred.all&apos;unità/3=deb-cred.unità
    /// </summary>
    public short tb_arrott { get; set; }

    /// <summary>
    /// F24: l&apos;eventuale credito può essere utilizzato in compensaz. sulla delega   (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_creuti { get; set; } = null!;

    /// <summary>
    /// F24: durata massima, in mesi, dell&apos;utilizzo del credito in compensazione sulla delega
    /// </summary>
    public short tb_mesi { get; set; }

    /// <summary>
    /// F24: sez.appart.: 2=Erario, 3=INPS, 4=Regioni, 5=Enti locali e ICI, 6=Altri Enti
    /// </summary>
    public short tb_sezio { get; set; }

    /// <summary>
    /// F24: sottosezioni sez. 4-Regioni/Enti Locali e 5-Altri enti: 1=Regioni/Inail, 2=Enti loc./Altri en.
    /// </summary>
    public short tb_sotsez { get; set; }
}
