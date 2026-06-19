using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Destinazioni diverse Clienti/Fornitori
/// </summary>
[PrimaryKey("dd_conto", "dd_coddest", "codditt")]
[Table("destdiv")]
public partial class destdiv
{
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
    /// Listino applicato (-9999 usa listino di anagra)
    /// </summary>
    public short dd_listino { get; set; }

    /// <summary>
    /// Codice ufficio pubblica amministrazione (per fattura elettronica)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? dd_coduffpa { get; set; }

    /// <summary>
    /// Trasporto A cura di (X = eredita)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dd_acuradi { get; set; } = null!;

    /// <summary>
    /// Cod. porto
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? dd_porto { get; set; }

    /// <summary>
    /// ECommerce: codice cliente da app. esterna
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? dd_contoweb { get; set; }

    /// <summary>
    /// ECommerce: versione cliente da app. esterna
    /// </summary>
    public int dd_contoversweb { get; set; }

    /// <summary>
    /// ECommerce: codice destinazione da app. esterna
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? dd_coddestweb { get; set; }

    /// <summary>
    /// ECommerce: versione destinazione da app. esterna
    /// </summary>
    public int dd_versweb { get; set; }

    /// <summary>
    /// Indirizzo posta elettronica certificata
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? dd_emailpec { get; set; }

    /// <summary>
    /// Codice EORI
    /// </summary>
    [StringLength(17)]
    [Unicode(false)]
    public string? dd_codeori { get; set; }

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

    /// <summary>
    /// Indirizzo posta elettronica SDI
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? dd_emailsdi { get; set; }

    /// <summary>
    /// Cod. agente 3
    /// </summary>
    public short dd_agente3 { get; set; }

    /// <summary>
    /// Cod. agente 4
    /// </summary>
    public short dd_agente4 { get; set; }

    /// <summary>
    /// Cod. agente 5
    /// </summary>
    public short dd_agente5 { get; set; }

    /// <summary>
    /// Accesso abilitato all&apos;area B2B per conto/destinazione (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dd_login { get; set; } = null!;

    /// <summary>
    /// Password per accesso a B2B per conto/destinazione
    /// </summary>
    [StringLength(25)]
    [Unicode(false)]
    public string? dd_pwdlogin { get; set; }

    /// <summary>
    /// Stampa prezzi su Offerte
    /// </summary>
    public int dd_przstpoff { get; set; }

    /// <summary>
    /// Stampa prezzi su Preventivi
    /// </summary>
    public int dd_przstpprev { get; set; }

    /// <summary>
    /// Stampa prezzi su Impegni Cliente
    /// </summary>
    public int dd_przstpimp { get; set; }

    /// <summary>
    /// Stampa prezzi su DDT Emessi
    /// </summary>
    public int dd_przstpddte { get; set; }

    /// <summary>
    /// Tipo stampa prezzi su Offerte
    /// </summary>
    public int dd_tipoprzstpoff { get; set; }

    /// <summary>
    /// Tipo stampa prezzi su Preventivi
    /// </summary>
    public int dd_tipoprzstpprev { get; set; }

    /// <summary>
    /// Tipo stampa prezzi su Impegni Clienti
    /// </summary>
    public int dd_tipoprzstpimp { get; set; }

    /// <summary>
    /// Tipo stampa prezzi su DDT Emessi
    /// </summary>
    public int dd_tipoprzstpddte { get; set; }

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    public int dd_codleaddest { get; set; }

    /// <summary>
    /// Cod. nostro presso di loro
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? dd_codnscol { get; set; }

    /// <summary>
    /// Visibile da modulo collegamento e-commerce (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dd_webvis { get; set; } = null!;

    /// <summary>
    /// Indirizzo obsoleto (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dd_obsoleto { get; set; } = null!;

    /// <summary>
    /// Codice appalto/contratto, gestito in tabappa
    /// </summary>
    public int dd_codappa { get; set; }

    /// <summary>
    /// telefono cellulare
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string? dd_cell { get; set; }
}
