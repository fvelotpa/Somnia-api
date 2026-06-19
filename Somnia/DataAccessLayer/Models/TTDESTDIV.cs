using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "dd_conto", "dd_coddest", "codditt")]
[Table("TTDESTDIV")]
public partial class TTDESTDIV
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice cliente/fornitore
    /// </summary>
    [Key]
    public int dd_conto { get; set; }

    /// <summary>
    /// Codice Destinazione
    /// </summary>
    [Key]
    public int dd_coddest { get; set; }

    /// <summary>
    /// Nome/Rag.Soc. destinazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? dd_nomdest { get; set; }

    /// <summary>
    /// Indirizzo destinazione
    /// </summary>
    [StringLength(70)]
    [Unicode(false)]
    public string? dd_inddest { get; set; }

    /// <summary>
    /// Cap destinazione
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? dd_capdest { get; set; }

    /// <summary>
    /// Localita&apos; destinazione
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? dd_locdest { get; set; }

    /// <summary>
    /// Provincia Destinazione
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? dd_prodest { get; set; }

    /// <summary>
    /// Turno di chiusura
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? dd_turno { get; set; }

    /// <summary>
    /// Telefono
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? dd_telef { get; set; }

    /// <summary>
    /// Codice Zona
    /// </summary>
    public short dd_codzona { get; set; }

    [StringLength(16)]
    [Unicode(false)]
    public string? dd_codfis { get; set; }

    [StringLength(11)]
    [Unicode(false)]
    public string? dd_pariva { get; set; }

    /// <summary>
    /// Num. fax
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? dd_faxtlx { get; set; }

    /// <summary>
    /// Cod agente
    /// </summary>
    public short dd_agente { get; set; }

    /// <summary>
    /// Cod. agente 2
    /// </summary>
    public short dd_agente2 { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? dd_email { get; set; }

    /// <summary>
    /// Tipo di trasmiss. messaggi preferita (S=e-mail, N=fax, W=winfax)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dd_usaem { get; set; } = null!;

    /// <summary>
    /// Cod. 1.o Vettore
    /// </summary>
    public short dd_vett { get; set; }

    /// <summary>
    /// Cod. 2.o Vettore
    /// </summary>
    public short dd_vett2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dd_deszona { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dd_descage { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dd_descage2 { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? dd_desvett { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? dd_desvett2 { get; set; }

    /// <summary>
    /// Nome/Rag.Soc. destinazione 2
    /// </summary>
    [StringLength(128)]
    [Unicode(false)]
    public string? dd_nomdest2 { get; set; }

    /// <summary>
    /// stato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? dd_stato { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? dd_note { get; set; }

    /// <summary>
    /// cod. comune
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? dd_codcomu { get; set; }

    [StringLength(28)]
    [Unicode(false)]
    public string? dd_codfisest { get; set; }

    /// <summary>
    /// stato federato/contea
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? dd_statofed { get; set; }

    /// <summary>
    /// Codice lead associato
    /// </summary>
    public int dd_codlead { get; set; }

    /// <summary>
    /// Coordinate geografiche - latitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? dd_latitud { get; set; }

    /// <summary>
    /// Coordinate geografiche - longitudine (coordinate tipo googlemaps)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? dd_longitud { get; set; }

    /// <summary>
    /// Soggetto NR : codice stato estero (x cod.ISO)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? dd_estcodiso { get; set; }

    /// <summary>
    ///                      numero identificativo IVA stato estero
    /// </summary>
    [StringLength(28)]
    [Unicode(false)]
    public string? dd_estpariva { get; set; }

    public short dd_agente3 { get; set; }

    public short dd_agente4 { get; set; }

    public short dd_agente5 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dd_descage3 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dd_descage4 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? dd_descage5 { get; set; }

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    public int dd_codleaddest { get; set; }
}
